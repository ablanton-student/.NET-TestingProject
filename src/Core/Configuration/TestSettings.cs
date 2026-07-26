using Microsoft.Extensions.Configuration;

namespace PawFolioQA.Core.Configuration;

/// <summary>
/// Strongly-typed test configuration, bound from appsettings.json and
/// overridable via environment variables (e.g. in CI) without editing files.
/// Environment variable format: TestSettings__BaseUrl=https://...
/// </summary>
public class TestSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string Browser { get; set; } = "chromium";
    public bool Headless { get; set; } = true;
    public int DefaultTimeoutMs { get; set; } = 30000;

    private static TestSettings? _instance;

    /// <summary>
    /// Loads settings once per test run. appsettings.local.json (gitignored)
    /// can be used for machine-specific overrides without touching source control.
    /// </summary>
    public static TestSettings Load()
    {
        if (_instance is not null)
        {
            return _instance;
        }

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var settings = new TestSettings();
        config.GetSection("TestSettings").Bind(settings);

        _instance = settings;
        return _instance;
    }
}
