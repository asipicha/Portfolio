using NUnit.Framework;
using Portfolio.Selenium.Pages;

namespace Portfolio.Selenium;

[TestFixture, NonParallelizable]
public class SauceTests : BrowserTest
{
    private SaucePage P => new(Driver, Wait);

    [Test, Category("Smoke"), Property("TC", "SD-01")]
    public void ValidLogin()
    {
        P.LoginValid();
        Assert.That(P.Names(), Is.Not.Empty);
    }

    [Test, Category("Smoke"), Property("TC", "SD-02")]
    public void AddToCart()
    {
        P.LoginValid();
        P.AddBackpack();
        Assert.That(P.Badge(), Is.EqualTo(1));
        P.OpenCart();
        Assert.That(P.CartCount(), Is.EqualTo(1));
    }

    [Test, Category("Smoke"), Property("TC", "SD-03")]
    public void CheckoutHappyPath()
    {
        P.LoginValid();
        P.AddBackpack();
        P.OpenCart();
        P.Checkout();
        P.CheckoutInfo();
        Assert.That(P.Finish(), Does.Contain("Thank you"));
    }

    [Test, Category("Regression"), Property("TC", "SD-04")]
    public void InvalidLogin()
    {
        P.Open();
        P.Login(password: "incorrect");
        Assert.That(P.Error(), Does.Contain("Username and password do not match"));
    }

    [Test, Category("Regression"), Property("TC", "SD-05")]
    public void LockedUser()
    {
        P.Open();
        P.Login("locked_out_user");
        Assert.That(P.Error(), Does.Contain("locked out"));
    }

    [Test, Category("Regression"), Property("TC", "SD-06")]
    public void Logout()
    {
        P.LoginValid();
        P.Logout();
        Assert.That(P.LoginVisible(), Is.True);
    }

    [Test, Category("Regression"), Property("TC", "SD-07")]
    public void RemoveFromCart()
    {
        P.LoginValid();
        P.AddBackpack();
        P.OpenCart();
        P.RemoveBackpack();
        Assert.That(P.CartCount(), Is.Zero);
    }

    [Test, Category("Regression"), Property("TC", "SD-08")]
    public void ContinueShopping()
    {
        P.LoginValid();
        P.AddBackpack();
        P.OpenCart();
        P.ContinueShopping();
        Assert.That(P.Names(), Is.Not.Empty);
        Assert.That(P.Badge(), Is.EqualTo(1));
    }

    [Test, Category("Regression"), Property("TC", "SD-09")]
    public void MissingFirstName()
    {
        P.LoginValid();
        P.AddBackpack();
        P.OpenCart();
        P.Checkout();
        P.CheckoutInfo(first: "");
        Assert.That(P.Error(), Does.Contain("First Name is required"));
    }

    [Test, Category("Regression"), Property("TC", "SD-10")]
    public void SortNameAscending()
    {
        P.LoginValid();
        P.Sort("az");
        var values = P.Names();
        Assert.That(values, Is.Not.Empty);
        Assert.That(values, Is.EqualTo(values.OrderBy(x => x, StringComparer.Ordinal).ToArray()));
    }

    [Test, Category("Regression"), Property("TC", "SD-11")]
    public void SortPriceAscending()
    {
        P.LoginValid();
        P.Sort("lohi");
        var values = P.Prices();
        Assert.That(values, Is.Not.Empty);
        Assert.That(values, Is.Ordered);
    }

    [Test, Category("Regression"), Property("TC", "SD-12")]
    public void ResetCart()
    {
        P.LoginValid();
        P.AddBackpack();
        Assert.That(P.Badge(), Is.EqualTo(1));
        P.Reset();
        Assert.That(P.Badge(), Is.Zero);
    }
}
