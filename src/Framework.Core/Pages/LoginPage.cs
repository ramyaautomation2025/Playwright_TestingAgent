using Framework.Core.Models;
using Microsoft.Playwright;
using Serilog;

namespace Framework.Core.Pages;

public class LoginPage : BasePage
{
    private const string UsernameInput = "#user-name";
    private const string PasswordInput = "#password";
    private const string LoginButton   = "#login-button";
    private const string ErrorMessage  = "[data-test='error']";

    public LoginPage(IPage page, ILogger log) : base(page, log) { }

    public async Task OpenAsync()
    {
        await NavigateAsync();
        await Page.WaitForSelectorAsync(LoginButton);
    }

    public async Task<InventoryPage> LoginAsync(User user)
    {
        Log.Information("Logging in as {User}", user.Username);
        await FillAsync(UsernameInput, user.Username);
        await FillAsync(PasswordInput, user.Password);
        await ClickAsync(LoginButton);
        return new InventoryPage(Page, Log);
    }

    public Task<string> GetErrorMessageAsync() => GetTextAsync(ErrorMessage);
}