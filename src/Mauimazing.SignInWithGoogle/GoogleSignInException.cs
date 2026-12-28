namespace Mauimazing.SignInWithGoogle;

/// <summary>
/// The exception that is thrown when Google can't sign the user in.
/// </summary>
/// <remarks>
/// <see cref="Error"/> tells you why the sign-in failed. A user who closes the sheet without signing in doesn't cause
/// this exception but an <see cref="OperationCanceledException"/>.
/// </remarks>
public sealed class GoogleSignInException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInException"/> class.
	/// </summary>
	public GoogleSignInException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public GoogleSignInException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInException"/> class with an error message and the
	/// exception that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public GoogleSignInException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInException"/> class with the reason of the failure and
	/// an error message.
	/// </summary>
	/// <param name="error">The reason the sign-in failed.</param>
	/// <param name="message">The message that describes the error.</param>
	public GoogleSignInException(GoogleSignInError error, string? message)
		: base(message)
	{
		Error = error;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleSignInException"/> class with the reason of the failure, an
	/// error message and the exception that caused it.
	/// </summary>
	/// <param name="error">The reason the sign-in failed.</param>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public GoogleSignInException(GoogleSignInError error, string? message, Exception? innerException)
		: base(message, innerException)
	{
		Error = error;
	}

	/// <summary>
	/// Gets the reason the sign-in failed.
	/// </summary>
	public GoogleSignInError Error { get; }
}
