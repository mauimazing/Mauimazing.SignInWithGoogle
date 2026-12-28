namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// Options for <see cref="IGoogleSignIn.SignInAsync(GoogleSignInOptions, CancellationToken)"/>: the server that the ID
/// token is for, and which accounts the user can choose from.
/// </summary>
/// <remarks>
/// Options are immutable, so you can share an instance between sign-ins, and create a variation of it with a
/// <see langword="with"/> expression.
/// </remarks>
public sealed record GoogleSignInOptions
{
	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInOptions"/> class.
	/// </summary>
	/// <param name="serverClientId">
	/// The OAuth client ID of your server. In Google Cloud, it is the ID of the client of the type "Web application".
	/// </param>
	/// <exception cref="ArgumentNullException"><paramref name="serverClientId"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="serverClientId"/> is empty or consists only of white-space characters.
	/// </exception>
	public GoogleSignInOptions(string serverClientId)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(serverClientId);

		ServerClientId = serverClientId;
	}

	/// <summary>
	/// Gets the OAuth client ID of your server, which Google issues the ID token for.
	/// </summary>
	/// <remarks>
	/// This is the ID of the client of the type "Web application" in your Google Cloud project, not the ID of the
	/// client of the type "Android". Your server finds it in the <c>aud</c> claim of the ID token.
	/// </remarks>
	public string ServerClientId { get; }

	/// <summary>
	/// Gets a value indicating whether the user can choose only from the Google Accounts that have already
	/// authorized your app. The default is <see langword="false"/>.
	/// </summary>
	/// <remarks>
	/// With <see langword="false"/>, the user can also choose an account that hasn't signed in to your app before,
	/// which is how new users sign up. With <see langword="true"/>, the sign-in fails with
	/// <see cref="GoogleSignInError.NoAccountAvailable"/> when no account on the device has authorized your app. To
	/// offer returning users only their own accounts, sign in with <see langword="true"/> first, and sign in again
	/// with <see langword="false"/> after that error.
	/// </remarks>
	public bool FilterByAuthorizedAccounts { get; init; }
}
