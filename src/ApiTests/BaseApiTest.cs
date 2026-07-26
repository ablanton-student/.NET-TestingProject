using PawFolioQA.Core.Configuration;
using RestSharp;
using NUnit.Framework;


namespace PawFolioQA.ApiTests;

/// <summary>
/// Base class for all API test fixtures. Provides a single configured
/// RestClient per test class pointed at the API base URL from config,
/// so individual tests only need to describe the request/response.
/// </summary>
public abstract class BaseApiTest
{
    protected static readonly TestSettings Settings = TestSettings.Load();
    protected RestClient Client { get; private set; } = null!;

    [SetUp]
    public void CreateClient()
    {
        var options = new RestClientOptions(Settings.ApiBaseUrl)
        {
            ThrowOnAnyError = false,
            Timeout = TimeSpan.FromMilliseconds(Settings.DefaultTimeoutMs)
        };
        Client = new RestClient(options);
    }

    [TearDown]
    public void DisposeClient()
    {
        Client.Dispose();
    }
}
