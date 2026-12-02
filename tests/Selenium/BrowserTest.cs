using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace Portfolio.Selenium;

public abstract class BrowserTest
{
    protected IWebDriver Driver = null!;
    protected WebDriverWait Wait = null!;

    [SetUp]
    public void StartBrowser()
    {
        var options = new FirefoxOptions();
        if (Environment.GetEnvironmentVariable("HEADLESS") != "false")
            options.AddArgument("-headless");
        Driver = new FirefoxDriver(options);
        Driver.Manage().Window.Size = new System.Drawing.Size(1440, 900);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
        Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    [TearDown]
    public void StopBrowser()
    {
        if (Driver is null) return;
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, $"{Guid.NewGuid():N}.png");
                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(path);
                TestContext.AddTestAttachment(path, "Failure screenshot");
            }
        }
        catch (Exception ex) { TestContext.WriteLine($"Screenshot unavailable: {ex.Message}"); }
        finally { Driver.Dispose(); Driver = null!; }
    }
}

public abstract class PageObject(IWebDriver driver, WebDriverWait wait)
{
    protected IWebDriver Driver { get; } = driver;
    protected WebDriverWait Wait { get; } = wait;
    protected IWebElement Visible(By by) => Wait.Until(d => d.FindElements(by).FirstOrDefault(e => e.Displayed))!;
    protected void Click(By by) => Wait.Until(d => d.FindElements(by).FirstOrDefault(e => e.Displayed && e.Enabled))!.Click();
    protected void Fill(By by, string text) { var e = Visible(by); e.Clear(); if (text.Length > 0) e.SendKeys(text); }
    protected void Route(string fragment) => Wait.Until(d => d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
}
