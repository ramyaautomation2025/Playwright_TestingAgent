using Allure.Net.Commons;
using Allure.NUnit;
using Framework.Core.Config;
using Framework.Core.Drivers;
using Framework.Core.Logging;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Serilog;

namespace Framework.Tests;

[TestFixture]
[AllureNUnit]
public abstract class BaseTest
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;
    protected ILogger Log = null!;

    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        Log = LogManager.GetLogger();
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await BrowserFactory.LaunchAsync(Playwright);
        Log.Information("Running against {Env}", ConfigManager.Environment);
    }

    [SetUp]
    public async Task Setup()
    {
        Context = await Browser.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            IgnoreHTTPSErrors = true
        });
        await Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
        Page = await Context.NewPageAsync();
        Page.SetDefaultTimeout(ConfigManager.Settings.DefaultTimeoutMs);
        Log.Information("===== START {Test} =====", TestContext.CurrentContext.Test.Name);
    }

    [TearDown]
    public async Task Teardown()
    {
        var c = TestContext.CurrentContext;
        var failed = c.Result.Outcome.Status == TestStatus.Failed;
        var name = c.Test.Name;

        if (failed)
        {
            Log.Error("Test FAILED: {Test}", name);
            var shot = Path.Combine(c.WorkDirectory, $"{name}.png");
            await Page.ScreenshotAsync(new() { Path = shot, FullPage = true });
            AllureApi.AddAttachment("screenshot", "image/png", shot);

            var trace = Path.Combine(c.WorkDirectory, $"{name}-trace.zip");
            await Context.Tracing.StopAsync(new() { Path = trace });
            AllureApi.AddAttachment("trace", "application/zip", trace);
        }
        else
        {
            await Context.Tracing.StopAsync();
        }

        await Context.CloseAsync();
        Log.Information("===== END {Test} [{Status}] =====", name, c.Result.Outcome.Status);
    }

    [OneTimeTearDown]
    public async Task GlobalTeardown()
    {
        await Browser.CloseAsync();
        Playwright.Dispose();
    }
}