using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mauimazing.SignInWithGoogle.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private const string GoogleServerClientId = "";

	private static readonly GoogleSignInOptions? _options =
		string.IsNullOrWhiteSpace(GoogleServerClientId) ? null : new GoogleSignInOptions(GoogleServerClientId);

	private readonly IGoogleSignIn _googleSignIn;

	private bool _isSigningIn;

	private GoogleSignInResult? _result;

	private string _signInStatus;

	public MainViewModel(IGoogleSignIn googleSignIn)
	{
		ArgumentNullException.ThrowIfNull(googleSignIn);

		_googleSignIn = googleSignIn;

		var device = DeviceInfo.Current;

		IsSupported = googleSignIn.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Sign in with Google is available" : "Sign in with Google isn't available";
		StatusDetail = GetStatusDetail(IsSupported, device);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(GoogleSignIn.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(googleSignIn, GoogleSignIn.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";

		_signInStatus = GetSignInStatus(IsSupported);

		SignInCommand = new Command(async () => await SignInAsync(), () => IsSupported && _options is not null && !IsSigningIn);
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command SignInCommand { get; }

	public bool IsSigningIn
	{
		get => _isSigningIn;
		private set
		{
			if (SetProperty(ref _isSigningIn, value))
			{
				SignInCommand.ChangeCanExecute();
			}
		}
	}

	public string SignInStatus
	{
		get => _signInStatus;
		private set => SetProperty(ref _signInStatus, value);
	}

	public bool HasResult => _result is not null;

	public string Email => _result is null ? string.Empty : _result.Email ?? "None";

	public string DisplayName => _result is null ? string.Empty : _result.DisplayName ?? "None";

	public string UserName => _result is null ? string.Empty : FormatName(_result.GivenName, _result.FamilyName);

	public string ProfilePicture => _result is null ? string.Empty : _result.ProfilePictureUri?.ToString() ?? "None";

	public string IdToken => _result is null ? string.Empty : Shorten(_result.IdToken);

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private async Task SignInAsync()
	{
		if (_options is null)
		{
			return;
		}

		IsSigningIn = true;
		SignInStatus = "Waiting for Sign in with Google…";

		try
		{
			var result = await _googleSignIn.SignInAsync(_options);

			SetResult(result);
			SignInStatus = "Signed in. A server has to verify the ID token.";
		}
		catch (OperationCanceledException exception)
		{
			SetResult(null);
			SignInStatus = exception.InnerException is null
				? "The sign-in was canceled."
				: $"The sign-in was canceled. Android reported: {exception.InnerException.Message}";
		}
		catch (GoogleSignInException exception)
		{
			SetResult(null);
			SignInStatus = $"Sign-in failed with {nameof(GoogleSignInError)}.{exception.Error}: {exception.Message}";
		}
		catch (Exception exception)
		{
			SetResult(null);
			SignInStatus = $"Sign-in failed: {exception.Message}";
		}
		finally
		{
			IsSigningIn = false;
		}
	}

	private void SetResult(GoogleSignInResult? result)
	{
		_result = result;

		OnPropertyChanged(nameof(HasResult));
		OnPropertyChanged(nameof(Email));
		OnPropertyChanged(nameof(DisplayName));
		OnPropertyChanged(nameof(UserName));
		OnPropertyChanged(nameof(ProfilePicture));
		OnPropertyChanged(nameof(IdToken));
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		OnPropertyChanged(propertyName);

		return true;
	}

	private void OnPropertyChanged(string? propertyName) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string FormatName(string? givenName, string? familyName)
	{
		var name = $"{givenName} {familyName}".Trim();

		return name.Length == 0 ? "None" : name;
	}

	private static string Shorten(string? token) =>
		token switch
		{
			null => "None",
			{ Length: > 24 } => $"{token[..24]}…",
			_ => token,
		};

	private static string GetSignInStatus(bool isSupported)
	{
		if (!isSupported)
		{
			return "Sign in with Google isn't available on this device.";
		}

		return _options is null
			? $"Set {nameof(GoogleServerClientId)} in MainViewModel.cs to the ID of your OAuth client of the type \"Web application\" to try Sign in with Google."
			: "Tap Sign in with Google to show the sign-in sheet of Google.";
	}

	private static string GetStatusDetail(bool isSupported, IDeviceInfo device)
	{
		if (device.Platform == DevicePlatform.Android)
		{
			if (isSupported)
			{
				return "Google Play services are installed and up to date, so Android can show the Google sign-in sheet.";
			}

			return device.DeviceType == DeviceType.Virtual
				? "Google Play services are missing, turned off or out of date. Use an emulator image that includes Google Play, or a physical phone."
				: "Google Play services are missing, turned off or out of date, so the Google sign-in sheet isn't available.";
		}

		if (device.Platform == DevicePlatform.iOS)
		{
			return "Google has no system sign-in sheet on iOS, and the plugin doesn't support Google's browser flow yet.";
		}

		if (device.Platform == DevicePlatform.MacCatalyst)
		{
			return "Google has no system sign-in dialog on macOS, and the plugin doesn't support Google's browser flow yet.";
		}

		if (device.Platform == DevicePlatform.WinUI)
		{
			return "Google has no system sign-in dialog on Windows, and the plugin doesn't support Google's browser flow yet.";
		}

		return isSupported
			? "This device can use Sign in with Google."
			: "The plugin has no Sign in with Google flow for this platform.";
	}
}
