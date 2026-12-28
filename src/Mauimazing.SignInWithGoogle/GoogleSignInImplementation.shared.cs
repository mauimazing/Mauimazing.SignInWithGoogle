namespace Mauimazing.SignInWithGoogle;

internal sealed partial class GoogleSignInImplementation : IGoogleSignIn
{
	public Task<GoogleSignInResult> SignInAsync(GoogleSignInOptions options, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(options);

		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<GoogleSignInResult>(cancellationToken);
		}

		if (!IsSupported)
		{
			return Task.FromException<GoogleSignInResult>(new FeatureNotSupportedException(
				$"Sign in with Google isn't available on this device. Check {nameof(IGoogleSignIn)}.{nameof(IsSupported)} first."));
		}

		return SignInOnPlatformAsync(options, cancellationToken);
	}

	private static async Task<GoogleSignInResult> SignInOnPlatformAsync(GoogleSignInOptions options, CancellationToken cancellationToken)
	{
		try
		{
			return await MainThread.InvokeOnMainThreadAsync(() => SignInOnMainThreadAsync(options, cancellationToken)).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (GoogleSignInException or FeatureNotSupportedException or InvalidOperationException or OperationCanceledException))
		{
			throw new GoogleSignInException(
				GoogleSignInError.Unknown,
				$"Sign in with Google failed unexpectedly. ({exception.GetType().Name}: {exception.Message})",
				exception);
		}
	}

	private static partial Task<GoogleSignInResult> SignInOnMainThreadAsync(GoogleSignInOptions options, CancellationToken cancellationToken);
}
