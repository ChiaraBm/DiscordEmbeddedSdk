using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

var clientId = app.Configuration.GetValue<string>("Discord:ClientId");
var clientSecret = app.Configuration.GetValue<string>("Discord:ClientSecret");

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.MapPost("/token", async context =>
{
    using var sr = new StreamReader(context.Request.Body);
    var content = await sr.ReadToEndAsync();

    using var httpClient = new HttpClient();

    var request = new HttpRequestMessage(HttpMethod.Post, "https://discord.com/api/oauth2/token");
    request.Content = new FormUrlEncodedContent(new Dictionary<string, string>()
    {
        {
            "client_id",
            clientId
        },
        {
            "client_secret",
            clientSecret
        },
        {
            "grant_type",
            "authorization_code"
        },
        {
            "code",
            content
        }
    });

    var response = await httpClient.SendAsync(request);

    response.EnsureSuccessStatusCode();

    var jsonText = await response.Content.ReadAsStringAsync();
    var json = JsonNode.Parse(jsonText);

    var accessToken = json["access_token"].GetValue<string>();

    context.Response.StatusCode = 200;
    await context.Response.WriteAsync(accessToken);
});

app.MapFallbackToFile("index.html");

app.Run();