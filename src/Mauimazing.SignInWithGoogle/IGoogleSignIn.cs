namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// Signs users in with their Google Account through Sign in with Google.
/// </summary>
/// <remarks>
/// Use <see cref="GoogleSignIn.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingSignInWithGoogle(MauiAppBuilder)"/> and inject
/// <see cref="IGoogleSignIn"/>.
/// </remarks>
public interface IGoogleSignIn
{
	/// <summary>
	/// Gets a value indicating whether Sign in with Google is available on the current device.
	/// </summary>
	/// <remarks>
	/// On Android, <see langword="true"/> when Google Play services, which show the Google sign-in sheet, are installed,
	/// turned on and up to date. Always <see langword="false"/> on iOS, Mac Catalyst and Windows, where the plugin has
	/// no Sign in with Google flow yet.
	/// </remarks>
	bool IsSupported { get; }
}
