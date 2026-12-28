namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// Provides static access to the <see cref="IGoogleSignIn"/> implementation for the current platform.
/// </summary>
public static class GoogleSignIn
{
	private static IGoogleSignIn? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IGoogleSignIn"/> implementation for the current platform.
	/// </summary>
	public static IGoogleSignIn Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new GoogleSignInImplementation());

	internal static void SetDefault(IGoogleSignIn? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
