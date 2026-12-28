namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// The result of a sign-in with <see cref="IGoogleSignIn"/>: the ID token that your server verifies, and the profile
/// of the Google Account that the user chose.
/// </summary>
/// <remarks>
/// The app can't judge the ID token itself, because a tampered app could fake the answer. Send <see cref="IdToken"/>
/// to your server, and trust who the user is only after your server has verified the token. The other values are
/// there to show the account in your app.
/// </remarks>
public sealed class GoogleSignInResult
{
	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInResult"/> class.
	/// </summary>
	/// <param name="idToken">The ID token, a JSON Web Token that Google signed.</param>
	/// <param name="email">The email address of the Google Account, or <see langword="null"/>.</param>
	/// <param name="displayName">The name that Google shows for the account, or <see langword="null"/>.</param>
	/// <param name="givenName">The given name of the user, or <see langword="null"/>.</param>
	/// <param name="familyName">The family name of the user, or <see langword="null"/>.</param>
	/// <param name="profilePictureUri">The address of the profile picture, or <see langword="null"/>.</param>
	/// <exception cref="ArgumentNullException"><paramref name="idToken"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="idToken"/> is empty.</exception>
	public GoogleSignInResult(
		string idToken,
		string? email = null,
		string? displayName = null,
		string? givenName = null,
		string? familyName = null,
		Uri? profilePictureUri = null)
	{
		ArgumentException.ThrowIfNullOrEmpty(idToken);

		IdToken = idToken;
		Email = email;
		DisplayName = displayName;
		GivenName = givenName;
		FamilyName = familyName;
		ProfilePictureUri = profilePictureUri;
	}

	/// <summary>
	/// Gets the ID token, a JSON Web Token (JWT) that Google signed and that your server verifies.
	/// </summary>
	/// <remarks>
	/// Your server checks the signature with Google's public keys, that the token was issued by
	/// <c>accounts.google.com</c> or <c>https://accounts.google.com</c> for
	/// <see cref="GoogleSignInOptions.ServerClientId"/>, and that it hasn't expired. The <c>sub</c> claim of the
	/// token is the identifier of the user. It is unique among all Google Accounts and never reused.
	/// </remarks>
	public string IdToken { get; }

	/// <summary>
	/// Gets the email address of the Google Account, or <see langword="null"/> when Google sent none.
	/// </summary>
	/// <remarks>
	/// Don't identify the user by this address, because a Google Account can have different email addresses over
	/// time. Your server identifies the user by the <c>sub</c> claim of <see cref="IdToken"/>.
	/// </remarks>
	public string? Email { get; }

	/// <summary>
	/// Gets the name that Google shows for the account, or <see langword="null"/> when Google sent none.
	/// </summary>
	public string? DisplayName { get; }

	/// <summary>
	/// Gets the given name of the user, or <see langword="null"/> when Google sent none.
	/// </summary>
	public string? GivenName { get; }

	/// <summary>
	/// Gets the family name of the user, or <see langword="null"/> when Google sent none.
	/// </summary>
	public string? FamilyName { get; }

	/// <summary>
	/// Gets the address of the profile picture of the account, or <see langword="null"/> when Google sent none.
	/// </summary>
	public Uri? ProfilePictureUri { get; }

	internal static GoogleSignInResult FromCredential(
		string? idToken,
		string? email,
		string? displayName,
		string? givenName,
		string? familyName,
		string? profilePictureUri)
	{
		if (string.IsNullOrWhiteSpace(idToken))
		{
			throw new GoogleSignInException(GoogleSignInError.InvalidResponse, "Google returned a credential without an ID token.");
		}

		return new GoogleSignInResult(
			idToken,
			NullIfEmpty(email),
			NullIfEmpty(displayName),
			NullIfEmpty(givenName),
			NullIfEmpty(familyName),
			Uri.TryCreate(profilePictureUri, UriKind.Absolute, out var uri) ? uri : null);
	}

	private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
