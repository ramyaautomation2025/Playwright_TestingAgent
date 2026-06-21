using Allure.NUnit;
using Allure.NUnit.Attributes;
using AwesomeAssertions.Execution;
using Framework.Core.Api;
using Framework.Core.Config;
using Framework.Core.Logging;
using Framework.Core.Models;
using Microsoft.Playwright;
using NUnit.Framework;

namespace Framework.Tests.Api;

[TestFixture]
[AllureNUnit]
[AllureSuite("API - Posts")]
public class PostApiTests
{
    private IPlaywright _playwright = null!;
    private ApiClient _api = null!;

    [OneTimeSetUp]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();
        _api = await ApiClient.CreateAsync(
            _playwright, ConfigManager.Settings.ApiBaseUrl, LogManager.GetLogger());
    }

    [Test]
    [AllureName("GET /posts/1 returns the expected post")]
    public async Task GetPost_ReturnsExpectedPost()
    {
        var res = await _api.GetAsync("/posts/1");
        Assert.That(res.Status, Is.EqualTo(200));

        var post = await ApiClient.DeserializeAsync<Post>(res);
        post.Should().NotBeNull();
    using (new AssertionScope())
    {
        post!.Id.Should().Be(1);
        post.UserId.Should().BePositive();
        post.Title.Should().NotBeNullOrWhiteSpace();
        post.Body.Should().NotBeNullOrWhiteSpace();
    }
}

    [Test]
    [AllureName("POST /posts creates a resource (201)")]
    public async Task CreatePost_Returns201()
    {
        var body = new { title = "SDET Interview", body = "Playwright C#", userId = 99 };
        var res = await _api.PostAsync("/posts", body);

        Assert.That(res.Status, Is.EqualTo(201));
        var created = await ApiClient.DeserializeAsync<Post>(res);
         // structural equality on selected members — one assertion, whole object
        created.Should().BeEquivalentTo(new
        {
        Title = "SDET Interview",
        Body  = "Playwright C#",
        UserId = 99
        }, opts => opts.ExcludingMissingMembers());
    }

    [Test]
    [AllureName("DELETE /posts/1 returns 200")]
    public async Task DeletePost_Returns200()
    {
        var res = await _api.DeleteAsync("/posts/1");
        Assert.That(res.Status, Is.EqualTo(200));
    }

    [OneTimeTearDown]
    public async Task Cleanup() => await _api.DisposeAsync();
}