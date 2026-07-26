using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using PawFolioQA.Core.Configuration;
using NUnit.Framework;

namespace PawFolioQA.UiTests;

/// <summary>
/// Base class for all UI test fixtures. Inherits Playwright's PageTest, which
/// gives every test class its own isolated Browser/Context/Page and handles
/// setup/teardown automatically. Individual test classes should extend this
/// rather than PageTest directly, so config and conventions stay in one place.
/// </summary>
public abstract class BaseUiTest : PageTest
{
    protected static readonly TestSettings Settings = TestSettings.Load();

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = Settings.BaseUrl,
        IgnoreHTTPSErrors = true,
        // Captures a trace only for failed tests - retained by GitHub Actions
        // as a debugging artifact. See docs/TestStrategy.md.
    };

    [SetUp]
    public void ConfigureTimeouts()
    {
        Page.SetDefaultTimeout(Settings.DefaultTimeoutMs);
    }

    /// <summary>
    /// Captures a screenshot on failure and attaches it to the test context
    /// so it shows up in the Allure/NUnit report without extra plumbing.
    /// </summary>
    [TearDown]
    public async Task CaptureArtifactsOnFailure()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            var fileName = $"{TestContext.CurrentContext.Test.Name}-failure.png".Replace(' ', '_');
            var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
            TestContext.AddTestAttachment(path, "Failure screenshot");
        }
    }
}
