using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using System.Text.RegularExpressions;

namespace Portfolio.Playwright.Pages;

public class TodoPage(IPage page)
{
    private ILocator Input => page.Locator(".new-todo");
    public ILocator Items => page.Locator(".todo-list li");
    public ILocator Item(string title) => Items.Filter(new() { Has = page.Locator("label").Filter(new() { HasTextRegex = new Regex("^" + Regex.Escape(title) + "$") }) });
    public ILocator Completed => page.Locator(".todo-list li.completed");
    public async Task Open() { await page.GotoAsync(Environment.GetEnvironmentVariable("TODO_BASE_URL") ?? "https://demo.playwright.dev/todomvc/"); await Expect(Input).ToBeVisibleAsync(); }
    public async Task Add(string title) { await Input.FillAsync(title); await Input.PressAsync("Enter"); await Expect(Item(title)).ToBeVisibleAsync(); }
    public async Task Toggle(string title) => await Item(title).Locator(".toggle").CheckAsync();
    public async Task Edit(string title, string replacement) { var item = Item(title); await item.Locator("label").DblClickAsync(); var edit = page.Locator(".todo-list li.editing .edit"); await edit.FillAsync(replacement); await page.Locator("h1").ClickAsync(); }
    public async Task Delete(string title) { var item = Item(title); await item.HoverAsync(); await item.Locator(".destroy").ClickAsync(); }
    public async Task Filter(string name) => await page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).ClickAsync();
    public async Task ToggleAll() => await page.Locator("label[for='toggle-all']").ClickAsync();
    public async Task ClearCompleted() => await page.GetByRole(AriaRole.Button, new() { Name = "Clear completed" }).ClickAsync();
}
