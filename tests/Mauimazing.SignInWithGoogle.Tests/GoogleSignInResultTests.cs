namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class GoogleSignInResultTests
{
	private const string PictureAddress = "https://lh3.googleusercontent.com/a/picture";

	[Fact]
	public void Constructor_WithAllValues_SetsProperties()
	{
		var picture = new Uri(PictureAddress);

		var result = new GoogleSignInResult("token", "ada@example.com", "Ada Lovelace", "Ada", "Lovelace", picture);

		Assert.Equal("token", result.IdToken);
		Assert.Equal("ada@example.com", result.Email);
		Assert.Equal("Ada Lovelace", result.DisplayName);
		Assert.Equal("Ada", result.GivenName);
		Assert.Equal("Lovelace", result.FamilyName);
		Assert.Same(picture, result.ProfilePictureUri);
	}

	[Fact]
	public void Constructor_WithIdTokenOnly_HasNoOptionalValues()
	{
		var result = new GoogleSignInResult("token");

		Assert.Null(result.Email);
		Assert.Null(result.DisplayName);
		Assert.Null(result.GivenName);
		Assert.Null(result.FamilyName);
		Assert.Null(result.ProfilePictureUri);
	}

	[Fact]
	public void Constructor_NullIdToken_Throws() =>
		Assert.Throws<ArgumentNullException>("idToken", () => new GoogleSignInResult(null!));

	[Fact]
	public void Constructor_EmptyIdToken_Throws() =>
		Assert.Throws<ArgumentException>("idToken", () => new GoogleSignInResult(string.Empty));

	[Fact]
	public void ToString_DoesNotRevealToken()
	{
		var text = new GoogleSignInResult("secret-token", "ada@example.com").ToString();

		Assert.DoesNotContain("secret-token", text, StringComparison.Ordinal);
	}

	[Fact]
	public void FromCredential_WithAllValues_SetsProperties()
	{
		var result = GoogleSignInResult.FromCredential("header.payload.signature", "ada@example.com", "Ada Lovelace", "Ada", "Lovelace", PictureAddress);

		Assert.Equal("header.payload.signature", result.IdToken);
		Assert.Equal("ada@example.com", result.Email);
		Assert.Equal("Ada Lovelace", result.DisplayName);
		Assert.Equal("Ada", result.GivenName);
		Assert.Equal("Lovelace", result.FamilyName);
		Assert.Equal(new Uri(PictureAddress), result.ProfilePictureUri);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void FromCredential_MissingProfile_ReturnsNull(string? value)
	{
		var result = GoogleSignInResult.FromCredential("token", value, value, value, value, value);

		Assert.Equal("token", result.IdToken);
		Assert.Null(result.Email);
		Assert.Null(result.DisplayName);
		Assert.Null(result.GivenName);
		Assert.Null(result.FamilyName);
		Assert.Null(result.ProfilePictureUri);
	}

	[Fact]
	public void FromCredential_ProfilePictureThatIsNoAbsoluteUri_ReturnsNull()
	{
		var result = GoogleSignInResult.FromCredential("token", null, null, null, null, "picture.png");

		Assert.Null(result.ProfilePictureUri);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void FromCredential_MissingIdToken_ThrowsInvalidResponse(string? idToken)
	{
		var exception = Assert.Throws<GoogleSignInException>(() =>
			GoogleSignInResult.FromCredential(idToken, "ada@example.com", "Ada Lovelace", "Ada", "Lovelace", PictureAddress));

		Assert.Equal(GoogleSignInError.InvalidResponse, exception.Error);
	}
}
