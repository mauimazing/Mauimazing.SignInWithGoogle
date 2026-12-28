using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// Extension methods for registering Mauimazing.SignInWithGoogle with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IGoogleSignIn"/> as a singleton that resolves to <see cref="GoogleSignIn.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingSignInWithGoogle(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => GoogleSignIn.Default);

		return builder;
	}
}
