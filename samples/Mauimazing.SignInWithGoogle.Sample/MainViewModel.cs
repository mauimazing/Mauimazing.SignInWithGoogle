namespace Mauimazing.SignInWithGoogle.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IGoogleSignIn googleSignIn)
	{
		ArgumentNullException.ThrowIfNull(googleSignIn);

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
	}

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

	private static string FormatBool(bool value) => value ? "true" : "false";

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
