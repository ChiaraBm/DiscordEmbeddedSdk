namespace DiscordEmbeddedSdk;

/// <summary>
/// Represents an error returned by the Discord Embedded App SDK, containing an error code and message.
/// </summary>
public class DiscordException : Exception
{
    /// <summary>
    /// The Discord RPC error code associated with this exception (e.g. <c>4006</c> for invalid scope or unauthenticated).
    /// </summary>
    public int Code { get; private set; }

    /// <summary>
    /// Initializes a new instance of <see cref="DiscordException"/> with the specified message and error code.
    /// </summary>
    /// <param name="message">The error message returned by the Discord SDK.</param>
    /// <param name="code">The Discord RPC error code.</param>
    public DiscordException(string message, int code) : base(message)
    {
        Code = code;
    }

    /// <summary>
    /// Returns a string representation of the exception in the format <c>BlazorEas.DiscordException: (code) message</c>.
    /// </summary>
    /// <returns>A formatted string containing the error code and message.</returns>
    public override string ToString()
    {
        return $"DiscordEmbeddedSdk.DiscordException: ({Code}) {Message}";
    }
}