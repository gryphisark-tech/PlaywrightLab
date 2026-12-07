
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.IO;

namespace PlaywrightLab;

[TestFixture]
public class TodoTests : PageTest
{
    private TodoPage _todo = null!;

    [SetUp]
    public async Task GoToApp()
    {
        _todo = new TodoPage(Page);
        await _todo.GotoAsync();
    }

    [SetUp]
    public async Task StartTracing()
    {
        await Context.Tracing.StartAsync(new()
        {
            Title = TestContext.CurrentContext.Test.Name,
            Screenshots = true,
            Snapshots = true,
            Sources = true
            
        });
    }

    [TearDown]
    public async Task StopTracing()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed;
        
        Directory.CreateDirectory(Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces"));

        await Context.Tracing.StopAsync(new()
        {
            Path = failed
                ? Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces", $"{TestContext.CurrentContext.Test.Name}.zip") : null
        });
    }

    [Test]
    public async Task CanAddATodo()
    {
        await _todo.AddAsync("Buy an apple");

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] { "Buy an apple" });

        await Expect(_todo.Counter)
            .ToHaveTextAsync("1 item left");
    }

    [Test]
    public async Task CanCompleteATodo()
    {
        await _todo.AddAsync("Wash the car");
        await _todo.CompleteAsync("Wash the car");

        await Expect(_todo.Todo("Wash the car")
            .GetByRole(Microsoft.Playwright.AriaRole.Checkbox))
            .ToBeCheckedAsync();

        await Expect(_todo.Counter)
            .ToHaveTextAsync("0 items left");
    }

    [Test]
    public async Task CanFilterByStatus()
    {
        await _todo.AddAsync("Buy an apple");
        await _todo.AddAsync("Wash the car");
        await _todo.AddAsync("Call the doctor");

        await _todo.CompleteAsync("Wash the car");

        await _todo.FilterAsync("Active");

        await Expect(Page)
            .ToHaveURLAsync(new Regex("#/active$"));

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] { "Buy an apple", "Call the doctor" });

        await _todo.FilterAsync("Completed");

        await Expect(Page)
            .ToHaveURLAsync(new Regex("#/completed$"));

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] { "Wash the car" });

        await _todo.FilterAsync("All");

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] {
                "Buy an apple",
                "Wash the car",
                "Call the doctor"
            });
    }

    [Test]
    public async Task CanClearCompletedTodos()
    {
        await _todo.AddAsync("Buy an apple");
        await _todo.AddAsync("Wash the car");
        await _todo.AddAsync("Call the doctor");

        await _todo.CompleteAsync("Buy an apple");
        await _todo.CompleteAsync("Call the doctor");

        await Expect(_todo.ClearCompleted)
            .ToBeVisibleAsync();

        await _todo.ClearCompletedAsync();

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] { "Wash the car" });

        await Expect(_todo.ClearCompleted)
            .ToBeHiddenAsync();

        await Expect(_todo.Counter)
            .ToHaveTextAsync("1 item left");
    }

    [Test]
    public async Task CanEditATodo()
    {
        await _todo.AddAsync("Buy an apple");

        await _todo.BeginEditAsync("Buy an apple");
        await _todo.UpdateEditAsync("Buy two apples");

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] { "Buy two apples" });
    }

    [Test]
    public async Task EscapeCancelsAnEdit()
    {
        await _todo.AddAsync("Buy an apple");

        await _todo.BeginEditAsync("Buy an apple");
        await _todo.CancelEditAsync("Buy two apples");

        await Expect(_todo.TodoTitles)
            .ToHaveTextAsync(new[] { "Buy an apple" });
    }
}
