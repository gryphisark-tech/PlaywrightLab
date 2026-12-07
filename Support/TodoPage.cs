
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightLab;

public class TodoPage
{
    private readonly IPage _page;

    // Constructor
    public TodoPage(IPage page) => _page = page;

    // Locators
    public ILocator NewTodoInput => _page.GetByPlaceholder("What needs to be done?");

    public ILocator Todos => _page.GetByTestId("todo-item");

    public ILocator TodoTitles => _page.GetByTestId("todo-title");

    public ILocator Counter => _page.GetByTestId("todo-count");

    public ILocator ClearCompleted => _page.GetByRole(AriaRole.Button,
            new() { Name = "Clear completed" });

    public ILocator EditBox => _page.GetByRole(AriaRole.Textbox,
            new() { Name = "Edit" });

    // Locator helper
    public ILocator Todo(string text) => Todos.Filter(new() { HasText = text });

    // Navigation
    public async Task GotoAsync() => await _page.GotoAsync(TestConfig.BaseUrl);

    // Actions
    public async Task AddAsync(string text)
    {
        await NewTodoInput.FillAsync(text);
        await NewTodoInput.PressAsync("Enter");
    }

    public async Task CompleteAsync(string text) => await Todo(text)
            .GetByRole(AriaRole.Checkbox)
            .CheckAsync();

    public async Task FilterAsync(string name) => await _page.GetByRole(AriaRole.Link,
            new() { Name = name }).ClickAsync();

    public async Task ClearCompletedAsync() => await ClearCompleted.ClickAsync();

    public async Task BeginEditAsync(string text) => await Todo(text)
            .GetByTestId("todo-title")
            .DblClickAsync();

    public async Task UpdateEditAsync(string newText)
    {
        await EditBox.FillAsync(newText);
        await EditBox.PressAsync("Enter");
    }

    public async Task CancelEditAsync(string attemptedText)
    {
        await EditBox.FillAsync(attemptedText);
        await EditBox.PressAsync("Escape");
    }
}
