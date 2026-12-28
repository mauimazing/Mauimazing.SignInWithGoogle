using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class GoogleSignInTests : IDisposable
{
	private static readonly GoogleSignInOptions _options = new("1234567890-example.apps.googleusercontent.com");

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

	[Fact]
	public void SignInAsync_NullOptions_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("options", () => { _ = GoogleSignIn.Default.SignInAsync(null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void SignInAsync_NullOptionsAndCanceledToken_ThrowsArgumentNullException()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();

		Assert.Throws<ArgumentNullException>("options", () => { _ = GoogleSignIn.Default.SignInAsync(null!, cancellationTokenSource.Token); });
	}

	[Fact]
	public async Task SignInAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = GoogleSignIn.Default.SignInAsync(_options, cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task SignInAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			GoogleSignIn.Default.SignInAsync(_options, TestContext.Current.CancellationToken));

	[Fact]
	public async Task SignInAsync_WithAccountFilterOnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			GoogleSignIn.Default.SignInAsync(_options with { FilterByAuthorizedAccounts = true }, TestContext.Current.CancellationToken));

	private sealed class FakeGoogleSignIn : IGoogleSignIn
	{
		public bool IsSupported => true;

		public Task<GoogleSignInResult> SignInAsync(GoogleSignInOptions options, CancellationToken cancellationToken = default) =>
			Task.FromResult(new GoogleSignInResult("token"));
	}
}
