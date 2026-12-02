using NUnit.Framework;
using Portfolio.Playwright.Pages;
using static Microsoft.Playwright.Assertions;

namespace Portfolio.Playwright;

[TestFixture, NonParallelizable]
public class SauceTests : BrowserTest
{
    private SaucePage P => new(Page);

    [Test, Category("Smoke"), Property("TC", "SD-01")]
    public async Task ValidLogin()
    {
        await P.LoginValid();
        await Expect(Page.Locator(".inventory_list")).ToBeVisibleAsync();
    }

    [Test, Category("Regression"), Property("TC", "SD-04")]
    public async Task InvalidLogin()
    {
        await P.Open();
        await P.Login(password: "incorrect");
        await Expect(P.Error).ToContainTextAsync("Username and password do not match");
    }

    [Test, Category("Regression"), Property("TC", "SD-06")]
    public async Task Logout()
    {
        await P.LoginValid();
        await P.Logout();
        await Expect(P.LoginButton).ToBeVisibleAsync();
    }

    [Test, Category("Smoke"), Property("TC", "SD-02")]
    public async Task AddToCart()
    {
        await P.LoginValid();
        await P.AddBackpack();
        await Expect(P.Badge).ToHaveTextAsync("1");
    }

    [Test, Category("Regression"), Property("TC", "SD-07")]
    public async Task RemoveFromCart()
    {
        await P.LoginValid();
        await P.AddBackpack();
        await P.OpenCart();
        await Expect(P.CartItems).ToHaveCountAsync(1);
        await P.ContinueShopping();
        await P.RemoveBackpack();
        await P.OpenCart();
        await Expect(P.CartItems).ToHaveCountAsync(0);
    }

    [Test, Category("Smoke"), Property("TC", "SD-03")]
    public async Task CheckoutHappyPath()
    {
        await P.LoginValid();
        await P.AddBackpack();
        await P.OpenCart();
        await P.Checkout();
        await P.FillCheckout();
        await P.Finish();
        await Expect(P.Complete).ToContainTextAsync("Thank you");
    }

    [Test, Category("Regression"), Property("TC", "SD-13")]
    public async Task MissingPostalCode()
    {
        await P.LoginValid();
        await P.AddBackpack();
        await P.OpenCart();
        await P.Checkout();
        await P.FillCheckout("");
        await Expect(P.Error).ToContainTextAsync("Postal Code is required");
    }
}
