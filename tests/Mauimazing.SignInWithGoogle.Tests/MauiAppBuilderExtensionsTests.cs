namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class MauiAppBuilderExtensionsTests
{
	[Fact]
	public void UseMauimazingSignInWithGoogle_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingSignInWithGoogle(null!));

	[Fact]
	public void UseMauimazingSignInWithGoogle_ReturnsSameBuilder()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false);

		Assert.Same(builder, builder.UseMauimazingSignInWithGoogle());
	}
}
