using Framework.Core.Config;
using Microsoft.Playwright;

namespace Framework.Core.Drivers;

public static class BrowserFactory
{
    public static async Task<IBrowser> LaunchAsync(IPlaywright playwright)
    {
        var s = ConfigManager.Settings;
        var opts = new BrowserTypeLaunchOptions { Headless = s.Headless };

        return s.Browser.ToLowerInvariant() switch
        {
            "firefox" => await playwright.Firefox.LaunchAsync(opts),
            "webkit"  => await playwright.Webkit.LaunchAsync(opts),
            _         => await playwright.Chromium.LaunchAsync(opts)
        };
    }
}