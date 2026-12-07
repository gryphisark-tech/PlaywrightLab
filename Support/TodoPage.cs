using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightLab;

public class TodoPage
{
    private readonly IPage _page;

    public ILocator NewTodoInput => _page.GetByPlaceholder("What needs to be done?");
    public ILocator Todos => _page.GetByTestId("todo-item");
    public ILocator TodoTitles => _page.GetByTestId("todo-title");
    public ILocator Counter => _page.GetByTestId("todo-count");
    public ILocator ClearCompleted => _page.GetByRole(AriaRole.Button, new() { Name = "Clear completed"});
    public ILocator EditBox => _page.GetByRole(AriaRole.Textbox, new() { Name = "Edit" });
    public ILocator Todo(string text) => Todos.Filter(new() { HasText = text });

    public async Task GotoAsync() => await _page.GotoAsync("https://demo.playwright.dev/todomvc");

    public async Task AddAsync(string text)
    {
        await NewTodoInput.FillAsync(text);
        await NewTodoInput.PressAsync("Enter");
    }

    public async Task CompleteAsync(string text) => await Todo(text).GetByRole(AriaRole.Checkbox).CheckAsync();

    public async Task FilterAsync(string name) => await _page.GetByRole(AriaRole.Link, new() { Name = name }).ClickAsync();
}