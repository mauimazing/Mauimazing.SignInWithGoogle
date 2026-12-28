namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class GoogleSignInOptionsTests
{
	private const string ServerClientId = "1234567890-example.apps.googleusercontent.com";

	[Fact]
	public void Constructor_WithServerClientId_SetsItAndDoesNotFilterAccounts()
	{
		var options = new GoogleSignInOptions(ServerClientId);

		Assert.Equal(ServerClientId, options.ServerClientId);
		Assert.False(options.FilterByAuthorizedAccounts);
	}

	[Fact]
	public void Constructor_NullServerClientId_Throws() =>
		Assert.Throws<ArgumentNullException>("serverClientId", () => new GoogleSignInOptions(null!));

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void Constructor_EmptyServerClientId_Throws(string value) =>
		Assert.Throws<ArgumentException>("serverClientId", () => new GoogleSignInOptions(value));

	[Fact]
	public void With_ChangesOnlyTheGivenOption()
	{
		var options = new GoogleSignInOptions(ServerClientId);

		var variation = options with { FilterByAuthorizedAccounts = true };

		Assert.Equal(ServerClientId, variation.ServerClientId);
		Assert.True(variation.FilterByAuthorizedAccounts);
		Assert.False(options.FilterByAuthorizedAccounts);
	}

	[Fact]
	public void Equals_SameValues_AreEqual() =>
		Assert.Equal(
			new GoogleSignInOptions(ServerClientId) { FilterByAuthorizedAccounts = true },
			new GoogleSignInOptions(ServerClientId) { FilterByAuthorizedAccounts = true });

	[Fact]
	public void Equals_DifferentServerClientId_AreNotEqual() =>
		Assert.NotEqual(new GoogleSignInOptions(ServerClientId), new GoogleSignInOptions("another-client-id"));

	[Fact]
	public void Equals_DifferentFilter_AreNotEqual() =>
		Assert.NotEqual(
			new GoogleSignInOptions(ServerClientId),
			new GoogleSignInOptions(ServerClientId) { FilterByAuthorizedAccounts = true });
}
