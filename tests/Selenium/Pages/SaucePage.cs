using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Portfolio.Selenium.Pages;

public class SaucePage(IWebDriver driver, WebDriverWait wait) : PageObject(driver, wait)
{
    private static By TestId(string value) => By.CssSelector($"[data-test='{value}']");
    public void Open() => Driver.Navigate().GoToUrl(Environment.GetEnvironmentVariable("SAUCE_BASE_URL") ?? "https://www.saucedemo.com/");
    public void Login(string user = "standard_user", string password = "secret_sauce")
    { Fill(TestId("username"), user); Fill(TestId("password"), password); Click(TestId("login-button")); }
    public void LoginValid() { Open(); Login(); ExpectInventory(); }
    public void ExpectInventory() { Route("inventory.html"); Visible(By.CssSelector(".inventory_list")); }
    public string Error() => Visible(TestId("error")).Text;
    public void AddBackpack() => Click(TestId("add-to-cart-sauce-labs-backpack"));
    public void OpenCart() { Click(By.CssSelector(".shopping_cart_link")); Route("cart.html"); }
    public int Badge() => Driver.FindElements(By.CssSelector(".shopping_cart_badge")).Select(x => int.Parse(x.Text)).DefaultIfEmpty(0).First();
    public int CartCount() => Driver.FindElements(By.CssSelector(".cart_item")).Count;
    public void RemoveBackpack() => Click(TestId("remove-sauce-labs-backpack"));
    public void ContinueShopping() { Click(TestId("continue-shopping")); ExpectInventory(); }
    public void Checkout() { Click(TestId("checkout")); Route("checkout-step-one.html"); }
    public void CheckoutInfo(string first = "Test", string last = "Candidate", string zip = "6000")
    { Fill(TestId("firstName"), first); Fill(TestId("lastName"), last); Fill(TestId("postalCode"), zip); Click(TestId("continue")); }
    public string Finish() { Route("checkout-step-two.html"); Visible(By.CssSelector(".summary_info")); Click(TestId("finish")); Route("checkout-complete.html"); return Visible(By.CssSelector(".complete-header")).Text; }
    public void Logout() { Click(By.Id("react-burger-menu-btn")); Click(By.Id("logout_sidebar_link")); Visible(TestId("login-button")); }
    public bool LoginVisible() => Visible(TestId("login-button")).Displayed;
    public void Reset() { Click(By.Id("react-burger-menu-btn")); Click(By.Id("reset_sidebar_link")); Click(By.Id("react-burger-cross-btn")); }
    public void Sort(string value) => new SelectElement(Visible(By.CssSelector(".product_sort_container"))).SelectByValue(value);
    public string[] Names() => Driver.FindElements(By.CssSelector(".inventory_item_name")).Select(x => x.Text).ToArray();
    public decimal[] Prices() => Driver.FindElements(By.CssSelector(".inventory_item_price")).Select(x => decimal.Parse(x.Text.TrimStart('$'), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
}
