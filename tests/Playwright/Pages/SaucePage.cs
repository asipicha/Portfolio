using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using System.Text.RegularExpressions;

namespace Portfolio.Playwright.Pages;

public class SaucePage(IPage page)
{
    private ILocator ByTest(string id) => page.Locator($"[data-test='{id}']");
    public ILocator Error => ByTest("error");
    public ILocator Badge => page.Locator(".shopping_cart_badge");
    public ILocator CartItems => page.Locator(".cart_item");
    public ILocator LoginButton => ByTest("login-button");
    public ILocator Complete => page.Locator(".complete-header");
    public async Task Open() => await page.GotoAsync(Environment.GetEnvironmentVariable("SAUCE_BASE_URL") ?? "https://www.saucedemo.com/");
    public async Task Login(string user = "standard_user", string password = "secret_sauce")
    { await ByTest("username").FillAsync(user); await ByTest("password").FillAsync(password); await LoginButton.ClickAsync(); }
    public async Task LoginValid() { await Open(); await Login(); await ExpectInventory(); }
    public async Task ExpectInventory() { await Expect(page).ToHaveURLAsync(new Regex(@"/inventory\.html$")); await Expect(page.Locator(".inventory_list")).ToBeVisibleAsync(); }
    public async Task AddBackpack() => await ByTest("add-to-cart-sauce-labs-backpack").ClickAsync();
    public async Task RemoveBackpack() => await ByTest("remove-sauce-labs-backpack").ClickAsync();
    public async Task OpenCart() { await page.Locator(".shopping_cart_link").ClickAsync(); await Expect(page).ToHaveURLAsync(new Regex(@"/cart\.html$")); }
    public async Task ContinueShopping() { await ByTest("continue-shopping").ClickAsync(); await ExpectInventory(); }
    public async Task Checkout() => await ByTest("checkout").ClickAsync();
    public async Task FillCheckout(string zip = "6000") { await ByTest("firstName").FillAsync("Test"); await ByTest("lastName").FillAsync("Candidate"); await ByTest("postalCode").FillAsync(zip); await ByTest("continue").ClickAsync(); }
    public async Task Finish() => await ByTest("finish").ClickAsync();
    public async Task Logout() { await page.Locator("#react-burger-menu-btn").ClickAsync(); await page.Locator("#logout_sidebar_link").ClickAsync(); }
}
