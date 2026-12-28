namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// The reason a sign-in with Google failed.
/// </summary>
public enum GoogleSignInError
{
	/// <summary>
	/// Google gave no specific reason, or the plugin doesn't recognize the reason. The message of the exception has
	/// what the platform reported.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// Google found no account that the user can sign in with. Either no Google Account is signed in on the device,
	/// or the user turned off sign-in prompts, or <see cref="GoogleSignInOptions.FilterByAuthorizedAccounts"/> is
	/// <see langword="true"/> and no account has authorized your app yet. In the last case, sign in again without
	/// the filter.
	/// </summary>
	NoAccountAvailable = 1,

	/// <summary>
	/// Something interrupted the sign-in. Trying again can work.
	/// </summary>
	Interrupted = 2,

	/// <summary>
	/// The app or the device isn't set up for the sign-in, for example because the device has no provider that can
	/// show the sign-in sheet. Retrying doesn't help until the setup is fixed.
	/// </summary>
	InvalidConfiguration = 3,

	/// <summary>
	/// Google answered the request with a response that the app can't use, for example a credential without an ID
	/// token.
	/// </summary>
	InvalidResponse = 4,
}
