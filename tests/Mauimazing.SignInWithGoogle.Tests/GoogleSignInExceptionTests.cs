namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class GoogleSignInExceptionTests
{
	[Fact]
	public void Constructor_WithoutError_HasUnknownError()
	{
		Assert.Equal(GoogleSignInError.Unknown, new GoogleSignInException().Error);
		Assert.Equal(GoogleSignInError.Unknown, new GoogleSignInException("message").Error);
		Assert.Equal(GoogleSignInError.Unknown, new GoogleSignInException("message", new InvalidOperationException()).Error);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new GoogleSignInException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void Constructor_WithError_SetsErrorAndMessage()
	{
		var exception = new GoogleSignInException(GoogleSignInError.NoAccountAvailable, "message");

		Assert.Equal(GoogleSignInError.NoAccountAvailable, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithErrorAndInnerException_SetsAll()
	{
		var innerException = new InvalidOperationException();

		var exception = new GoogleSignInException(GoogleSignInError.InvalidResponse, "message", innerException);

		Assert.Equal(GoogleSignInError.InvalidResponse, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
