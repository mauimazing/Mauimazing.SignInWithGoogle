namespace Mauimazing.SignInWithGoogle;

internal sealed partial class GoogleSignInImplementation
{
	public bool IsSupported => false;

	private static partial Task<GoogleSignInResult> SignInOnMainThreadAsync(GoogleSignInOptions options, CancellationToken cancellationToken) =>
		Task.FromException<GoogleSignInResult>(new FeatureNotSupportedException("This platform has no Sign in with Google."));
}
