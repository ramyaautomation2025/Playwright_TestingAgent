using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using AwesomeAssertions.Execution;
using Framework.Core.Models;
using Framework.Core.Pages;
using Framework.Core.Utils;
using NUnit.Framework;


namespace Framework.Tests.Web;

[TestFixture]
[AllureSuite("Web - Authentication")]
public class LoginTests : BaseTest
{
    private Dictionary<string, User> _users = null!;

    [SetUp]
    public void LoadData() =>
        _users = JsonDataReader.Read<Dictionary<string, User>>("TestData/users.json");

    [Test]
    [AllureName("Valid user logs in and reaches inventory")]
    [AllureSeverity(SeverityLevel.critical)]
    public async Task ValidLogin_LandsOnInventory()
    {
        var login = new LoginPage(Page, Log);
        await login.OpenAsync();

        var inventory = await login.LoginAsync(_users["standard"]);

       using (new AssertionScope())
    {
        (await inventory.IsLoadedAsync()).Should().BeTrue("inventory should render after login");
        (await inventory.GetTitleAsync()).Should().Be("Products");
    }
    }

    [Test]
    [AllureName("Locked-out user sees error")]
    [AllureSeverity(SeverityLevel.normal)]
    public async Task LockedUser_ShowsError()
    {
        var login = new LoginPage(Page, Log);
        await login.OpenAsync();
        await login.LoginAsync(_users["locked"]);       
        var error = await login.GetErrorMessageAsync();
        error.Should().Contain("locked out", "the locked user must be told why login failed");
        Page.Url.Should().NotContain("inventory", "a locked user must not reach the catalogue");

    }

    [Test]
    [AllureName("Add to cart updates badge")]
    public async Task AddToCart_UpdatesBadge()
    {
        var login = new LoginPage(Page, Log);
        await login.OpenAsync();
        var inv = await login.LoginAsync(_users["standard"]);

        await inv.AddItemToCartAsync("Sauce Labs Backpack");
        Assert.That(await inv.GetCartCountAsync(), Is.EqualTo("1"));
    }
}