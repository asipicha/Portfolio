using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;

namespace Portfolio.Api;

[TestFixture, NonParallelizable]
public class StoryTests
{
    private RestClient _client = null!;
    private WebApplication? _host;
    private readonly List<string> _created = new();
    private static object Story(string title) => new { title, description = "QA automation example", url = "" };
    private static string UniqueTitle() => $"Portfolio-{Guid.NewGuid():N}";
    private static JsonElement Json(RestResponse response) => JsonSerializer.Deserialize<JsonElement>(response.Content ?? "null");
    private static string RequiredEnv(string key) => Environment.GetEnvironmentVariable(key) is { Length: > 0 } value ? value : throw new InvalidOperationException($"Missing required environment variable: {key}");

    [OneTimeSetUp]
    public async Task Authenticate()
    {
        bool external = Environment.GetEnvironmentVariable("STORY_MODE") == "external";
        string url, user, password;
        if (external) { url = RequiredEnv("STORY_BASE_URL"); user = RequiredEnv("STORY_USER"); password = RequiredEnv("STORY_PASSWORD"); }
        else { _host = await StoryContractHost.Start(); url = _host.Urls.Single(); user = "local-user"; password = "local-only"; }
        TestContext.Progress.WriteLine(external ? "EXTERNAL integration mode" : "LOCAL contract-double mode (not external validation)");
        using var auth = new RestClient(url);
        var response = await auth.ExecuteAsync(new RestRequest("/api/User/Authentication", Method.Post).AddJsonBody(new { userName = user, password }));
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed; check the selected environment.");
        var token = Json(response).GetProperty("accessToken").GetString();
        Assert.That(token, Is.Not.Null.And.Not.Empty);
        _client = new RestClient(new RestClientOptions(url) { Authenticator = new JwtAuthenticator(token!) });
    }
    private Task<RestResponse> Send(string path, Method method, object? body = null)
    { var req = new RestRequest(path, method); if (body is not null) req.AddJsonBody(body); return _client.ExecuteAsync(req); }
    private async Task<string> Create(string title)
    {
        var response = await Send("/api/Story/Create", Method.Post, Story(title));
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var json = Json(response);
        var id = json.GetProperty("storyId").GetString();
        Assert.That(id, Is.Not.Null.And.Not.Empty);
        _created.Add(id!);
        Assert.That(json.GetProperty("msg").GetString(), Does.Contain("Successfully created").IgnoreCase);
        return id!;
    }
    private async Task<JsonElement> All()
    { var r = await Send("/api/Story/All", Method.Get); Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.OK)); var data = Json(r); Assert.That(data.ValueKind, Is.EqualTo(JsonValueKind.Array)); return data; }
    private static bool HasTitle(JsonElement array, string title) => array.EnumerateArray().Any(x => x.TryGetProperty("title", out var t) && t.GetString() == title);

    [Test, Category("API"), Property("TC", "API-01")]
    public async Task CreateStory()
    {
        var title = UniqueTitle();
        await Create(title);
        Assert.That(HasTitle(await All(), title), Is.True);
    }
    [Test, Category("API"), Property("TC", "API-02")]
    public async Task EditStory()
    {
        var id = await Create(UniqueTitle());
        var title = UniqueTitle();
        var r = await Send($"/api/Story/Edit/{id}", Method.Put, Story(title));
        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(Json(r).GetProperty("msg").GetString(), Does.Contain("Successfully edited").IgnoreCase);
        Assert.That(HasTitle(await All(), title), Is.True);
    }
    [Test, Category("API"), Property("TC", "API-03")]
    public async Task GetStories()
    {
        var title = UniqueTitle();
        await Create(title);
        Assert.That(HasTitle(await All(), title), Is.True);
    }
    [Test, Category("API"), Property("TC", "API-04")]
    public async Task DeleteStory()
    {
        var title = UniqueTitle();
        var id = await Create(title);
        var r = await Send($"/api/Story/Delete/{id}", Method.Delete);
        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.OK).Or.EqualTo(HttpStatusCode.NoContent));
        _created.Remove(id);
        if (r.StatusCode == HttpStatusCode.OK && !string.IsNullOrWhiteSpace(r.Content))
            Assert.That(Json(r).GetProperty("msg").GetString(), Does.Contain("Deleted successfully").IgnoreCase);
        Assert.That(HasTitle(await All(), title), Is.False);
    }
    [Test, Category("API"), Property("TC", "API-05")]
    public async Task MissingFields()
    {
        var r = await Send("/api/Story/Create", Method.Post, new { });
        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
    [Test, Category("API"), Property("TC", "API-06")]
    public async Task EditMissingStory()
    {
        var r = await Send($"/api/Story/Edit/{Guid.NewGuid()}", Method.Put, Story(UniqueTitle()));
        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.NotFound).Or.EqualTo(HttpStatusCode.BadRequest));
    }
    [Test, Category("API"), Property("TC", "API-07")]
    public async Task DeleteMissingStory()
    {
        var r = await Send($"/api/Story/Delete/{Guid.NewGuid()}", Method.Delete);
        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(Json(r).GetProperty("msg").GetString(), Does.Contain("Unable to delete").IgnoreCase);
    }
    [TearDown]
    public async Task Cleanup()
    {
        var errors = new List<string>();
        foreach (var id in _created.ToArray())
        {
            try { var r = await Send($"/api/Story/Delete/{id}", Method.Delete); if (r.StatusCode is HttpStatusCode.OK or HttpStatusCode.NoContent) _created.Remove(id); else errors.Add($"{id}: {r.StatusCode}"); }
            catch (Exception ex) { errors.Add($"{id}: {ex.GetType().Name}"); }
        }
        if (errors.Count > 0) Assert.Fail("Test-data cleanup failed: " + string.Join("; ", errors));
    }
    [OneTimeTearDown]
    public async Task Shutdown() { _client?.Dispose(); if (_host is not null) { await _host.StopAsync(); await _host.DisposeAsync(); } }
}
