using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.SignInWithGoogle.Tests;

public sealed class GoogleCredentialErrorTests
{
	private const string NoCredentialException = "androidx.credentials.exceptions.NoCredentialException";

	[Theory]
	[InlineData("androidx.credentials.exceptions.NoCredentialException", GoogleSignInError.NoAccountAvailable)]
	[InlineData("androidx.credentials.exceptions.GetCredentialInterruptedException", GoogleSignInError.Interrupted)]
	[InlineData("androidx.credentials.exceptions.GetCredentialProviderConfigurationException", GoogleSignInError.InvalidConfiguration)]
	[InlineData("androidx.credentials.exceptions.GetCredentialUnknownException", GoogleSignInError.Unknown)]
	[InlineData("androidx.credentials.exceptions.GetCredentialCustomException", GoogleSignInError.Unknown)]
	[InlineData("androidx.credentials.exceptions.publickeycredential.GetPublicKeyCredentialDomException", GoogleSignInError.Unknown)]
	[InlineData("java.lang.IllegalStateException", GoogleSignInError.Unknown)]
	public void CreateException_CredentialManagerException_MapsToError(string javaClassName, GoogleSignInError expected)
	{
		var exception = Assert.IsType<GoogleSignInException>(GoogleCredentialError.CreateException(javaClassName, "message"));

		Assert.Equal(expected, exception.Error);
	}

	[Fact]
	public void CreateException_CancellationException_IsOperationCanceledException()
	{
		var innerException = new InvalidOperationException();

		var exception = GoogleCredentialError.CreateException(
			"androidx.credentials.exceptions.GetCredentialCancellationException",
			"activity is cancelled by the user.",
			innerException);

		Assert.IsType<OperationCanceledException>(exception);
		Assert.EndsWith("(androidx.credentials.exceptions.GetCredentialCancellationException: activity is cancelled by the user.)", exception.Message, StringComparison.Ordinal);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void CreateException_UnsupportedException_IsFeatureNotSupportedException()
	{
		var innerException = new InvalidOperationException();

		var exception = GoogleCredentialError.CreateException(
			"androidx.credentials.exceptions.GetCredentialUnsupportedException",
			"Your device doesn't support credential manager",
			innerException);

		Assert.IsType<FeatureNotSupportedException>(exception);
		Assert.EndsWith("(androidx.credentials.exceptions.GetCredentialUnsupportedException: Your device doesn't support credential manager)", exception.Message, StringComparison.Ordinal);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void CreateException_UnsupportedExceptionWithoutInnerException_IsFeatureNotSupportedException()
	{
		var exception = GoogleCredentialError.CreateException("androidx.credentials.exceptions.GetCredentialUnsupportedException", null);

		Assert.IsType<FeatureNotSupportedException>(exception);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void CreateException_WithoutClassName_IsUnknown()
	{
		var exception = Assert.IsType<GoogleSignInException>(GoogleCredentialError.CreateException(null, "message"));

		Assert.Equal(GoogleSignInError.Unknown, exception.Error);
	}

	[Fact]
	public void CreateException_WithInnerException_KeepsIt()
	{
		var innerException = new InvalidOperationException();

		var exception = GoogleCredentialError.CreateException(NoCredentialException, "message", innerException);

		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void CreateException_WithClassNameAndMessage_AddsBothToMessage()
	{
		var exception = GoogleCredentialError.CreateException($" {NoCredentialException} ", " No credentials available ");

		Assert.EndsWith("(androidx.credentials.exceptions.NoCredentialException: No credentials available)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void CreateException_WithoutMessage_AddsOnlyClassNameToMessage(string? message)
	{
		var exception = GoogleCredentialError.CreateException(NoCredentialException, message);

		Assert.EndsWith("(androidx.credentials.exceptions.NoCredentialException)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void CreateException_WithoutClassName_AddsOnlyMessageToMessage(string? javaClassName)
	{
		var exception = GoogleCredentialError.CreateException(javaClassName, "message");

		Assert.Equal("Sign in with Google failed. (message)", exception.Message);
	}

	[Fact]
	public void CreateException_WithoutClassNameAndMessage_HasPlainMessage()
	{
		var exception = GoogleCredentialError.CreateException(null, null);

		Assert.Equal("Sign in with Google failed.", exception.Message);
	}

	[Fact]
	public void CreateException_NoCredentialException_NamesTheAccountFilter()
	{
		var exception = GoogleCredentialError.CreateException(NoCredentialException, null);

		Assert.Contains("GoogleSignInOptions.FilterByAuthorizedAccounts", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData("androidx.credentials.exceptions.GetCredentialUnknownException")]
	[InlineData("androidx.credentials.exceptions.GetCredentialCustomException")]
	public void CreateException_UnspecifiedError_HintsAtSetup(string javaClassName)
	{
		var exception = GoogleCredentialError.CreateException(javaClassName, null);

		Assert.Contains("GoogleSignInOptions.ServerClientId", exception.Message, StringComparison.Ordinal);
		Assert.Contains("SHA-1", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("androidx.credentials.exceptions.NoCredentialException")]
	[InlineData("androidx.credentials.exceptions.GetCredentialInterruptedException")]
	[InlineData("androidx.credentials.exceptions.GetCredentialProviderConfigurationException")]
	public void CreateException_SpecificError_DoesNotHintAtSetup(string? javaClassName)
	{
		var exception = GoogleCredentialError.CreateException(javaClassName, null);

		Assert.DoesNotContain("SHA-1", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateInvalidResponse_WithText_IsInvalidResponse()
	{
		var exception = GoogleCredentialError.CreateInvalidResponse("Google returned no credential.");

		Assert.Equal(GoogleSignInError.InvalidResponse, exception.Error);
		Assert.Equal("Google returned no credential.", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void CreateInvalidResponse_WithSourceMessageAndInnerException_KeepsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = GoogleCredentialError.CreateInvalidResponse("The credential is unreadable.", "source", " detail ", innerException);

		Assert.Equal(GoogleSignInError.InvalidResponse, exception.Error);
		Assert.Equal("The credential is unreadable. (source: detail)", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
