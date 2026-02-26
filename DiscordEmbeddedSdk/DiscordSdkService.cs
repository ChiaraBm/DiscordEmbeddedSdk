using System.Text.Json;
using System.Text.Json.Nodes;
using DiscordEmbeddedSdk.Data;
using Microsoft.JSInterop;

namespace DiscordEmbeddedSdk;

/// <summary>
/// A service wrapper around the Discord Embedded App SDK that provides strongly-typed methods
/// for authorizing and authenticating users, invoking SDK commands, subscribing to Discord events,
/// and managing Activity state within a Discord embedded application.
/// </summary>
/// <remarks>
/// Before calling any other method, <see cref="SetupAsync"/> must be called to load the JavaScript
/// interop module and initialize the SDK. After setup, call <see cref="ReadyAsync"/> to wait for
/// the SDK to establish a connection with the Discord client.
/// </remarks>
public partial class DiscordSdkService
{
    private readonly IJSRuntime JsRuntime;
    private IJSObjectReference? Module;

    /// <summary>
    /// Initializes a new instance of <see cref="DiscordSdkService"/> with the provided JS runtime.
    /// </summary>
    /// <param name="jsRuntime">The <see cref="IJSRuntime"/> used for JavaScript interop calls.</param>
    public DiscordSdkService(IJSRuntime jsRuntime)
    {
        JsRuntime = jsRuntime;
    }

    /// <summary>
    /// Loads the Discord SDK interop module and initializes it with the specified client ID.
    /// This must be called before any other method on this service.
    /// </summary>
    /// <param name="clientId">Your Discord application's client ID.</param>
    public async Task SetupAsync(string clientId)
    {
        Module = await JsRuntime.InvokeAsync<IJSObjectReference>(
            "import",
            $"/_content/DiscordEmbeddedSdk/interop.js?v={DateTimeOffset.UtcNow.Ticks}"
        );

        await Module.InvokeVoidAsync("setup", clientId);
    }

    /// <summary>
    /// Waits until the SDK has successfully connected to the Discord client and is ready to use.
    /// Should be called after <see cref="SetupAsync"/> before making any other SDK calls.
    /// </summary>
    public async Task ReadyAsync()
        => await HandleVoidAsync("ready");

    /// <summary>
    /// Closes the Activity with the specified RPC close code and reason message.
    /// </summary>
    /// <param name="code">The <see cref="RpcCloseCode"/> indicating the reason for closing (e.g. <c>CLOSE_NORMAL</c>).</param>
    /// <param name="message">A human-readable message describing why the app is being closed.</param>
    public async Task CloseAsync(RpcCloseCode code, string message)
        => await HandleVoidAsync("close", (int)code, message);

    /// <summary>
    /// Invokes a Discord SDK command that returns no result, deserializing and propagating any error response
    /// as a <see cref="DiscordException"/>.
    /// </summary>
    /// <param name="identifier">The SDK command name to invoke (e.g. <c>"ready"</c>, <c>"close"</c>).</param>
    /// <param name="parameters">Optional parameters to pass to the SDK command.</param>
    /// <exception cref="AggregateException">Thrown if <see cref="SetupAsync"/> has not been called, or if the interop response cannot be parsed.</exception>
    /// <exception cref="DiscordException">Thrown if the Discord SDK returns an error response containing a code and message.</exception>
    private async Task HandleVoidAsync(string identifier, params object[] parameters)
    {
        if (Module is null)
            throw new AggregateException($"You need to call {nameof(SetupAsync)} before calling any other api method");

        var resultJson = await Module.InvokeAsync<string>("runHandled", [identifier, .. parameters]);

        var json = JsonNode.Parse(resultJson);

        if (json == null)
            throw new AggregateException("Unable to process interop response");

        var isSuccess = json["isSuccess"]?.GetValue<bool>() ?? false;

        if (isSuccess)
            return;

        var data = json["data"];

        if (data == null)
            throw new AggregateException("Unable to handle exception data");

        var code = data["code"]?.GetValue<int>() ?? 0;
        var message = data["message"]?.GetValue<string>() ?? string.Empty;

        throw new DiscordException(message, code);
    }

    /// <summary>
    /// Invokes a Discord SDK command and deserializes the result into the specified type, propagating any
    /// error response as a <see cref="DiscordException"/>.
    /// </summary>
    /// <typeparam name="T">The expected return type to deserialize the response data into.</typeparam>
    /// <param name="identifier">The SDK command name to invoke (e.g. <c>"authenticate"</c>, <c>"getChannel"</c>).</param>
    /// <param name="parameters">Optional parameters to pass to the SDK command.</param>
    /// <returns>The deserialized response of type <typeparamref name="T"/>.</returns>
    /// <exception cref="AggregateException">Thrown if <see cref="SetupAsync"/> has not been called, or if the interop response cannot be parsed.</exception>
    /// <exception cref="DiscordException">Thrown if the Discord SDK returns an error response containing a code and message.</exception>
    private async Task<T> HandleAsync<T>(string identifier, params object[] parameters)
    {
        if (Module is null)
            throw new AggregateException($"You need to call {nameof(SetupAsync)} before calling any other api method");

        var resultJson = await Module.InvokeAsync<string>("runHandled", [identifier, .. parameters]);

        var json = JsonNode.Parse(resultJson);

        if (json == null)
            throw new AggregateException("Unable to process interop response");

        var isSuccess = json["isSuccess"]?.GetValue<bool>() ?? false;

        var data = json["data"];

        if (data == null)
            throw new AggregateException("Unable to handle data");

        if (isSuccess)
            return data.Deserialize<T>(SerializationContext.Default.Options)!;

        var code = data["code"]?.GetValue<int>() ?? 0;
        var message = data["message"]?.GetValue<string>() ?? string.Empty;

        throw new DiscordException(message, code);
    }
}