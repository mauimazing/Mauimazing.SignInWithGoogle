namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class GoogleSignInTests : IDisposable
{
	public void Dispose() => GoogleSignIn.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = GoogleSignIn.Default;
		var second = GoogleSignIn.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(GoogleSignIn.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeGoogleSignIn();

		GoogleSignIn.SetDefault(fake);

		Assert.Same(fake, GoogleSignIn.Default);
	}

	[Fact]
	public void UseMauimazingSignInWithGoogle_RegistersDefaultAsSingleton()
	{
		var fake = new FakeGoogleSignIn();
		GoogleSignIn.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingSignInWithGoogle();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IGoogleSignIn>());
	}

	private sealed class FakeGoogleSignIn : IGoogleSignIn
	{
		public bool IsSupported => true;
	}
}
