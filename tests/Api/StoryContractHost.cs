using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Portfolio.Api;

// Deterministic teaching double, not the original external Story-Spoiler service.
public static class StoryContractHost
{
    public record Story(string? Title, string? Description, string? Url);
    public record Login(string? UserName, string? Password);
    public static async Task<WebApplication> Start()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        var app = builder.Build();
        var stories = new ConcurrentDictionary<string, Story>();
        const string token = "local-test-token";
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/api/Story") && context.Request.Headers.Authorization.ToString() != $"Bearer {token}")
            { context.Response.StatusCode = 401; return; }
            await next();
        });
        app.MapPost("/api/User/Authentication", IResult (Login login) =>
            login.UserName == "local-user" && login.Password == "local-only" ? Results.Ok(new { accessToken = token }) : Results.Unauthorized());
        app.MapPost("/api/Story/Create", IResult (Story story) =>
        {
            if (string.IsNullOrWhiteSpace(story.Title) || string.IsNullOrWhiteSpace(story.Description)) return Results.BadRequest(new { msg = "Required fields missing" });
            var id = Guid.NewGuid().ToString(); stories[id] = story;
            return Results.Json(new { storyId = id, msg = "Successfully created!" }, statusCode: 201);
        });
        app.MapPut("/api/Story/Edit/{id}", IResult (string id, Story story) =>
        {
            if (!stories.ContainsKey(id)) return Results.NotFound(new { msg = "No spoilers" });
            stories[id] = story; return Results.Ok(new { msg = "Successfully edited" });
        });
        app.MapGet("/api/Story/All", () => Results.Ok(stories.Select(x => new { storyId = x.Key, title = x.Value.Title, description = x.Value.Description, url = x.Value.Url })));
        app.MapDelete("/api/Story/Delete/{id}", IResult (string id) => stories.TryRemove(id, out _) ? Results.Ok(new { msg = "Deleted successfully!" }) : Results.BadRequest(new { msg = "Unable to delete this story spoiler!" }));
        await app.StartAsync();
        return app;
    }
}
