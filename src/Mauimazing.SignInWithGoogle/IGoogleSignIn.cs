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

	/// <summary>
	/// Shows the Google sign-in sheet of the system and signs the user in with a Google Account.
	/// </summary>
	/// <param name="options">The client ID of your server, and which accounts the user can choose from.</param>
	/// <param name="cancellationToken">A token to cancel the sign-in.</param>
	/// <returns>
	/// The ID token that your server verifies, with the email address, the name and the profile picture of the account
	/// that the user chose.
	/// </returns>
	/// <remarks>
	/// <para>
	/// The app can't judge the ID token itself, because a tampered app could fake the answer. Send
	/// <see cref="GoogleSignInResult.IdToken"/> to your server, which verifies it with Google's public keys and then
	/// reads the identifier of the user from its <c>sub</c> claim.
	/// </para>
	/// <para>
	/// On Android, the sheet comes from Credential Manager and lists the Google Accounts on the device. Your Google
	/// Cloud project needs two OAuth clients: one of the type "Web application", whose ID you pass as
	/// <see cref="GoogleSignInOptions.ServerClientId"/>, and one of the type "Android" with the package name of your
	/// app and the SHA-1 fingerprint of the certificate that signs it.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one sign-in can run at a time. Canceling
	/// <paramref name="cancellationToken"/> ends the sign-in at once. The plugin also asks the system to cancel the
	/// request. If the system leaves the sheet open, the plugin ignores what the user does in it.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
	/// <exception cref="FeatureNotSupportedException">
	/// Sign in with Google isn't available on this device. <see cref="IsSupported"/> is <see langword="false"/>, or
	/// the device doesn't support Credential Manager.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another sign-in is still in progress, or the app has no activity to show the sheet in.
	/// </exception>
	/// <exception cref="GoogleSignInException">
	/// Google couldn't sign the user in. <see cref="GoogleSignInException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the sheet without signing in, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task<GoogleSignInResult> SignInAsync(GoogleSignInOptions options, CancellationToken cancellationToken = default);
}
