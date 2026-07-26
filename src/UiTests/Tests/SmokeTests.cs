using Microsoft.Playwright;
using NUnit.Framework;

namespace PawFolioQA.UiTests.Tests;

/// <summary>
/// Smoke suite: fast, high-confidence checks that the site is up and the
/// core navigation works. Intended to run on every PR before the fuller
/// regression suite runs nightly. See docs/TestStrategy.md for the
/// smoke vs. regression split rationale.
/// </summary>
[TestFixture]
[Category("Smoke")]
public class SmokeTests : BaseUiTest
{
    [Test]
    [Description("Home page loads and displays the expected site branding")]
    public async Task HomePage_Loads_Successfully()
    {
        var response = await Page.GotoAsync("/");

        Assert.That(response?.Ok, Is.True, "Home page did not return a 2xx response");
        await Expect(Page).ToHaveTitleAsync(new System.Text.RegularExpressions.Regex("Automation Exercise"));
    }

    [Test]
    [Description("Primary navigation links are present and lead to the Products page")]
    public async Task Navigation_To_Products_Page_Succeeds()
    {
        await Page.GotoAsync("/");

        await Page.GetByRole(AriaRole.Link, new() { Name = "Products" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/products"));
        await Expect(Page.GetByText("All Products")).ToBeVisibleAsync();
    }
}
