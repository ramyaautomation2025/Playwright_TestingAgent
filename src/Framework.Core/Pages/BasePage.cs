using Framework.Core.Config;
using Microsoft.Playwright;
using Serilog;

namespace Framework.Core.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly ILogger Log;

    protected BasePage(IPage page, ILogger log) { Page = page; Log = log; }

    protected async Task NavigateAsync(string path = "")
    {
        var url = $"{ConfigManager.Settings.BaseUrl.TrimEnd('/')}/{path}".TrimEnd('/');
        Log.Information("Navigating to {Url}", url);
        await Page.GotoAsync(url);
    }

    protected async Task ClickAsync(string selector)
    {
        Log.Debug("Click {Selector}", selector);
        await Page.ClickAsync(selector);
    }

    protected async Task FillAsync(string selector, string value)
    {
        Log.Debug("Fill {Selector}", selector);
        await Page.FillAsync(selector, value);
    }

    protected async Task<string> GetTextAsync(string selector)
        => (await Page.TextContentAsync(selector))?.Trim() ?? string.Empty;

    public Task<bool> IsVisibleAsync(string selector) => Page.IsVisibleAsync(selector);
}