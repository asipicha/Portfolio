using Microsoft.Playwright;
using NUnit.Framework;

namespace Portfolio.Playwright;

public abstract class BrowserTest
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;
    protected IPage Page = null!;

    [OneTimeSetUp]
    public async Task StartBrowser()
    {
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = Environment.GetEnvironmentVariable("HEADLESS") != "false" });
    }
    [SetUp]
    public async Task StartContext()
    {
        _context = await _browser!.NewContextAsync(new() { ViewportSize = new() { Width = 1440, Height = 900 } });
        await _context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
        Page = await _context.NewPageAsync();
    }
    [TearDown]
    public async Task CloseContext()
    {
        if (_context is null) return;
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts");
                Directory.CreateDirectory(dir);
                var stem = Guid.NewGuid().ToString("N");
                var trace = Path.Combine(dir, stem + ".zip");
                await _context.Tracing.StopAsync(new() { Path = trace });
                TestContext.AddTestAttachment(trace, "Playwright trace");
                var png = Path.Combine(dir, stem + ".png");
                await Page.ScreenshotAsync(new() { Path = png });
                TestContext.AddTestAttachment(png, "Failure screenshot");
            }
            else await _context.Tracing.StopAsync();
        }
        catch (Exception ex) { TestContext.WriteLine($"Diagnostic capture failed: {ex.Message}"); }
        finally { await _context.CloseAsync(); _context = null; }
    }
    [OneTimeTearDown]
    public async Task StopBrowser()
    { if (_browser is not null) await _browser.CloseAsync(); _playwright?.Dispose(); }
}
