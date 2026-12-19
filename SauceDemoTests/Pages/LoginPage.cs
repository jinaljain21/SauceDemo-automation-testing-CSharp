using Microsoft.Playwright;

namespace SauceDemoTests.Pages;

public class LoginPage {
    private const string Url = "https://www.saucedemo.com/";
    private readonly IPage _page;

    public LoginPage(IPage page) {
        _page = page;
    }

    private ILocator UsernameInput => _page.GetByTestId("username");
    private ILocator PasswordInput => _page.GetByTestId("password");
    private ILocator LoginButton => _page.GetByTestId("login-button");

    public async Task OpenAsync() {
        await _page.GotoAsync(Url);
    }

    public async Task LoginAsync(string username, string password) {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
