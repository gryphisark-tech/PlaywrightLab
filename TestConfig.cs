
using NUnit.Framework;

namespace PlaywrightLab;

public static class TestConfig
{
    public static string BaseUrl =>
        TestContext.Parameters.Get(
            "BaseUrl",
            "https://demo.playwright.dev/todomvc");

    public static string ApiBaseUrl =>
        TestContext.Parameters.Get(
            "ApiBaseUrl",
            "https://jsonplaceholder.typicode.com");
}
