namespace Mauimazing.SignInWithGoogle;

internal static class GoogleCredentialError
{
	public const string Cancellation = "androidx.credentials.exceptions.GetCredentialCancellationException";

	public const string Interrupted = "androidx.credentials.exceptions.GetCredentialInterruptedException";

	public const string NoCredential = "androidx.credentials.exceptions.NoCredentialException";

	public const string ProviderConfiguration = "androidx.credentials.exceptions.GetCredentialProviderConfigurationException";

	public const string Unknown = "androidx.credentials.exceptions.GetCredentialUnknownException";

	public const string Unsupported = "androidx.credentials.exceptions.GetCredentialUnsupportedException";

	private const string SetupHint =
		$"If it fails every time, check the OAuth clients of your Google Cloud project: {nameof(GoogleSignInOptions)}.{nameof(GoogleSignInOptions.ServerClientId)} has to be the ID of the client of the type \"Web application\", and a client of the type \"Android\" has to have the package name of the app and the SHA-1 fingerprint of the certificate that signed it.";

	public static Exception CreateException(string? javaClassName, string? message, Exception? innerException = null)
	{
		var source = Normalize(javaClassName);

		return source switch
		{
			Cancellation => new OperationCanceledException(Describe("The sign-in with Google was canceled.", source, message), innerException),

			Unsupported => CreateNotSupported(
				Describe("This device doesn't support Credential Manager, which Sign in with Google needs.", source, message),
				innerException),

			NoCredential => Create(
				GoogleSignInError.NoAccountAvailable,
				$"Google found no account that the user can sign in with. Either no Google Account is signed in on the device, or the user turned off sign-in prompts, or {nameof(GoogleSignInOptions)}.{nameof(GoogleSignInOptions.FilterByAuthorizedAccounts)} is true and no account has authorized the app yet."),

			Interrupted => Create(GoogleSignInError.Interrupted, "The sign-in with Google was interrupted. Try again."),

			ProviderConfiguration => Create(
				GoogleSignInError.InvalidConfiguration,
				"Android found no provider that can show the Google sign-in sheet. Google Play services may be missing, turned off or out of date."),

			Unknown => Create(GoogleSignInError.Unknown, $"Sign in with Google failed without a specific reason. {SetupHint}"),

			null => Create(GoogleSignInError.Unknown, "Sign in with Google failed."),

			_ => Create(GoogleSignInError.Unknown, $"Sign in with Google failed. {SetupHint}"),
		};

		GoogleSignInException Create(GoogleSignInError error, string text) =>
			new(error, Describe(text, source, message), innerException);
	}

	public static GoogleSignInException CreateInvalidResponse(string text, string? source = null, string? message = null, Exception? innerException = null) =>
		new(GoogleSignInError.InvalidResponse, Describe(text, source, message), innerException);

	private static FeatureNotSupportedException CreateNotSupported(string text, Exception? innerException) =>
		innerException is null ? new FeatureNotSupportedException(text) : new FeatureNotSupportedException(text, innerException);

	private static string Describe(string text, string? source, string? message) =>
		(Normalize(source), Normalize(message)) switch
		{
			(null, null) => text,
			(null, var detail) => $"{text} ({detail})",
			(var origin, null) => $"{text} ({origin})",
			var (origin, detail) => $"{text} ({origin}: {detail})",
		};

	private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
