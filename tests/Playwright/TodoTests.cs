using NUnit.Framework;
using Portfolio.Playwright.Pages;
using static Microsoft.Playwright.Assertions;

namespace Portfolio.Playwright;

[TestFixture, NonParallelizable]
public class TodoTests : BrowserTest
{
    private TodoPage P => new(Page);
    [SetUp] public async Task OpenTodo() => await P.Open();

    [Test, Category("Smoke"), Property("TC", "TD-01")]
    public async Task AddTodo()
    {
        await P.Add("Buy milk");
        await Expect(P.Items).ToHaveCountAsync(1);
    }

    [Test, Category("Regression"), Property("TC", "TD-15")]
    public async Task CompleteAndFilter()
    {
        await P.Add("Completed");
        await P.Add("Active");
        await P.Toggle("Completed");
        await P.Filter("Completed");
        await Expect(P.Items).ToHaveCountAsync(1);
        await Expect(P.Item("Completed")).ToBeVisibleAsync();
        await P.Filter("Active");
        await Expect(P.Item("Completed")).ToHaveCountAsync(0);
        await Expect(P.Item("Active")).ToBeVisibleAsync();
    }

    [Test, Category("Regression"), Property("TC", "TD-04")]
    public async Task EditTodo()
    {
        await P.Add("Original");
        await P.Edit("Original", "Updated");
        await Expect(P.Item("Updated")).ToBeVisibleAsync();
        await Expect(P.Item("Original")).ToHaveCountAsync(0);
    }

    [Test, Category("Regression"), Property("TC", "TD-06")]
    public async Task DeleteTodo()
    {
        await P.Add("Remove");
        await P.Delete("Remove");
        await Expect(P.Items).ToHaveCountAsync(0);
    }

    [Test, Category("Regression"), Property("TC", "TD-16")]
    public async Task ToggleAll()
    {
        await P.Add("A");
        await P.Add("B");
        await P.Add("C");
        await P.ToggleAll();
        await Expect(P.Completed).ToHaveCountAsync(3);
    }

    [Test, Category("Regression"), Property("TC", "TD-08")]
    public async Task ClearCompleted()
    {
        await P.Add("Done");
        await P.Add("Keep");
        await P.Toggle("Done");
        await P.ClearCompleted();
        await Expect(P.Items).ToHaveCountAsync(1);
        await Expect(P.Item("Keep")).ToBeVisibleAsync();
    }
}
