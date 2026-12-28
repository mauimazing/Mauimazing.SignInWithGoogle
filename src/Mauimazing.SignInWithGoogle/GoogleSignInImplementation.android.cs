using Android.Gms.Common;
using Android.Runtime;
using AndroidX.Core.Content;
using AndroidX.Credentials;
using Xamarin.GoogleAndroid.Libraries.Identity.GoogleId;

namespace Mauimazing.SignInWithGoogle;

internal sealed partial class GoogleSignInImplementation
{
	private static SignInSession? _session;

	public bool IsSupported
	{
		get
		{
			try
			{
				return Android.App.Application.Context is { } context
					&& GoogleApiAvailabilityLight.Instance.IsGooglePlayServicesAvailable(context) == ConnectionResult.Success;
			}
			catch (Java.Lang.Throwable)
			{
				return false;
			}
		}
	}

	private static partial Task<GoogleSignInResult> SignInOnMainThreadAsync(GoogleSignInOptions options, CancellationToken cancellationToken)
	{
		if (Volatile.Read(ref _session) is not null)
		{
			throw new InvalidOperationException("Another sign-in with Google is still in progress.");
		}

		var activity = Platform.CurrentActivity
			?? throw new InvalidOperationException("The app has no activity to show the Google sign-in sheet in.");

		using var optionBuilder = new GetGoogleIdOption.Builder();
		optionBuilder.SetServerClientId(options.ServerClientId);
		optionBuilder.SetFilterByAuthorizedAccounts(options.FilterByAuthorizedAccounts);
		using var option = optionBuilder.Build();

		using var requestBuilder = new GetCredentialRequest.Builder();
		requestBuilder.AddCredentialOption(option);
		using var request = requestBuilder.Build();

		var session = new SignInSession();
		Volatile.Write(ref _session, session);

		return session.RunAsync(activity, request, cancellationToken);
	}

	private sealed class SignInSession : Java.Lang.Object, ICredentialManagerCallback
	{
		private readonly TaskCompletionSource<GoogleSignInResult> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

		private readonly Android.OS.CancellationSignal _signal = new();

		private CancellationTokenRegistration _cancellation;

		public Task<GoogleSignInResult> RunAsync(Android.App.Activity activity, GetCredentialRequest request, CancellationToken cancellationToken)
		{
			_cancellation = cancellationToken.Register(() => Cancel(cancellationToken));

			if (_completion.Task.IsCompleted)
			{
				return _completion.Task;
			}

			try
			{
				var executor = ContextCompat.GetMainExecutor(activity)
					?? throw new GoogleSignInException(GoogleSignInError.Unknown, "Android returned no executor for the main thread.");

				using var manager = CredentialManager.Create(activity);
				manager.GetCredentialAsync(activity, request, _signal, executor, this);
			}
			catch
			{
				Finish();
				throw;
			}

			return _completion.Task;
		}

		public void OnResult(Java.Lang.Object? result)
		{
			Finish();

			try
			{
				_completion.TrySetResult(ReadResult(result));
			}
			catch (Exception exception)
			{
				_completion.TrySetException(exception);
			}
		}

		public void OnError(Java.Lang.Object? e)
		{
			Finish();

			try
			{
				var throwable = e.JavaCast<Java.Lang.Throwable>();

				_completion.TrySetException(GoogleCredentialError.CreateException(throwable?.Class?.Name, throwable?.LocalizedMessage, throwable));
			}
			catch (Exception exception)
			{
				_completion.TrySetException(exception);
			}
		}

		private static GoogleSignInResult ReadResult(Java.Lang.Object? result)
		{
			if (result.JavaCast<GetCredentialResponse>()?.Credential is not { } credential)
			{
				throw GoogleCredentialError.CreateInvalidResponse("Google returned no credential.");
			}

			if (credential.Type != GoogleIdTokenCredential.TypeGoogleIdTokenCredential)
			{
				throw GoogleCredentialError.CreateInvalidResponse("Google returned a credential that isn't a Google ID token credential.", credential.Type);
			}

			try
			{
				using var googleCredential = GoogleIdTokenCredential.CreateFrom(credential.Data);

				return GoogleSignInResult.FromCredential(
					googleCredential.IdToken,
					googleCredential.Id,
					googleCredential.DisplayName,
					googleCredential.GivenName,
					googleCredential.FamilyName,
					googleCredential.ProfilePictureUri?.ToString());
			}
			catch (GoogleIdTokenParsingException exception)
			{
				throw GoogleCredentialError.CreateInvalidResponse(
					"The Google ID library couldn't read the credential that Google returned.",
					exception.Class?.Name,
					exception.LocalizedMessage,
					exception);
			}
		}

		private void Cancel(CancellationToken cancellationToken)
		{
			if (!_completion.TrySetCanceled(cancellationToken))
			{
				return;
			}

			Release();

			try
			{
				_signal.Cancel();
			}
			catch (Java.Lang.Throwable)
			{
			}
		}

		private void Finish()
		{
			_cancellation.Dispose();
			Release();
		}

		private void Release() => Interlocked.CompareExchange(ref _session, null, this);
	}
}
