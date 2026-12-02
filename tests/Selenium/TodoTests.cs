using NUnit.Framework;
using Portfolio.Selenium.Pages;

namespace Portfolio.Selenium;

[TestFixture, NonParallelizable]
public class TodoTests : BrowserTest
{
    private TodoPage P => new(Driver, Wait);
    [SetUp] public void OpenTodo() => P.Open();

    [Test, Category("Smoke"), Property("TC", "TD-01")]
    public void AddTodo()
    {
        P.Add("Buy milk");
        P.ExpectTitles("Buy milk");
        Assert.That(P.ItemsLeft(), Is.EqualTo(1));
    }

    [Test, Category("Smoke"), Property("TC", "TD-02")]
    public void CompleteTodo()
    {
        P.Add("Pay bills");
        P.Toggle("Pay bills");
        Assert.That(P.Completed("Pay bills"), Is.True);
    }

    [Test, Category("Smoke"), Property("TC", "TD-03")]
    public void ClearCompleted()
    {
        P.Add("Call mom");
        P.Toggle("Call mom");
        P.ClearCompleted();
        P.ExpectTitles();
    }

    [Test, Category("Regression"), Property("TC", "TD-04")]
    public void EditWithEnter()
    {
        P.Add("Read book");
        P.Edit("Read book", "Read 20 pages");
        P.ExpectTitles("Read 20 pages");
    }

    [Test, Category("Regression"), Property("TC", "TD-05")]
    public void CancelWithEscape()
    {
        P.Add("Workout");
        P.Edit("Workout", "Changed", true);
        P.ExpectTitles("Workout");
    }

    [Test, Category("Regression"), Property("TC", "TD-06")]
    public void DeleteTask()
    {
        P.Add("Call mom");
        P.Delete("Call mom");
        P.ExpectTitles();
    }

    [Test, Category("Regression"), Property("TC", "TD-07")]
    public void Persistence()
    {
        P.Add("Reply to emails");
        P.Refresh();
        P.ExpectTitles("Reply to emails");
    }

    [Test, Category("Regression"), Property("TC", "TD-08")]
    public void ClearOnlyDone()
    {
        P.Add("Done");
        P.Add("Active");
        P.Toggle("Done");
        P.ClearCompleted();
        P.ExpectTitles("Active");
    }

    [Test, Category("Regression"), Property("TC", "TD-09")]
    public void FilterHash()
    {
        P.Add("Task");
        P.Filter("Active");
        Assert.That(P.Url, Does.Contain("#/active"));
        P.Filter("Completed");
        Assert.That(P.Url, Does.Contain("#/completed"));
    }

    [Test, Category("Regression"), Property("TC", "TD-10")]
    public void RejectEmpty()
    {
        P.Add("   ");
        P.ExpectTitles();
    }

    [Test, Category("Regression"), Property("TC", "TD-11")]
    public void DeleteOnlyTarget()
    {
        P.Add("Keep");
        P.Add("Remove");
        P.Delete("Remove");
        P.ExpectTitles("Keep");
    }

    [Test, Category("Regression"), Property("TC", "TD-12")]
    public void ClearMultipleCompleted()
    {
        P.Add("A");
        P.Add("B");
        P.Add("C");
        P.Toggle("A");
        P.Toggle("B");
        P.ClearCompleted();
        P.ExpectTitles("C");
    }

    [Test, Category("Regression"), Property("TC", "TD-13")]
    public void DuplicateTodos()
    {
        P.Add("Repeat");
        P.Add("Repeat");
        P.ExpectTitles("Repeat", "Repeat");
        Assert.That(P.ItemsLeft(), Is.EqualTo(2));
    }

    [Test, Category("Regression"), Property("TC", "TD-14")]
    public void ToggleCounter()
    {
        P.Add("Report");
        P.Add("Email");
        P.Toggle("Report");
        Assert.That(P.ItemsLeft(), Is.EqualTo(1));
        Assert.That(P.Completed("Report"), Is.True);
        Assert.That(P.Completed("Email"), Is.False);
    }
}
