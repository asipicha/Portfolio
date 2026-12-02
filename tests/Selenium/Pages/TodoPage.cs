using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Portfolio.Selenium.Pages;

public class TodoPage(IWebDriver driver, WebDriverWait wait) : PageObject(driver, wait)
{
    private static readonly By Input = By.CssSelector(".new-todo");
    private static readonly By Items = By.CssSelector(".todo-list li");
    public void Open() { Driver.Navigate().GoToUrl(Environment.GetEnvironmentVariable("TODO_BASE_URL") ?? "https://demo.playwright.dev/todomvc/"); Visible(Input); }
    public void Add(string text) { var e = Visible(Input); e.SendKeys(text); e.SendKeys(Keys.Enter); }
    public string[] Titles() => Driver.FindElements(Items).Select(x => x.FindElement(By.TagName("label")).Text).ToArray();
    private IWebElement Item(string title) => Wait.Until(d => d.FindElements(Items).FirstOrDefault(x => x.FindElement(By.TagName("label")).Text == title))!;
    public bool Completed(string title) => (Item(title).GetAttribute("class") ?? "").Split(' ').Contains("completed");
    public void Toggle(string title) => Item(title).FindElement(By.CssSelector(".toggle")).Click();
    public void Delete(string title) { var item = Item(title); new Actions(Driver).MoveToElement(item).Perform(); item.FindElement(By.CssSelector(".destroy")).Click(); }
    public void Edit(string title, string replacement, bool cancel = false)
    {
        var item = Item(title); new Actions(Driver).DoubleClick(item.FindElement(By.TagName("label"))).Perform();
        var edit = Visible(By.CssSelector(".todo-list li.editing .edit"));
        edit.SendKeys(Keys.Control + "a"); edit.SendKeys(replacement); edit.SendKeys(cancel ? Keys.Escape : Keys.Enter);
    }
    public void Filter(string name) => Click(By.LinkText(name));
    public string Url => Driver.Url;
    public void Refresh() { Driver.Navigate().Refresh(); Visible(Input); }
    public void ClearCompleted() => Click(By.CssSelector(".clear-completed"));
    public int ItemsLeft() => int.Parse(Visible(By.CssSelector(".todo-count strong")).Text);
    public void ExpectTitles(params string[] expected) => Wait.Until(_ => Titles().SequenceEqual(expected));
}
