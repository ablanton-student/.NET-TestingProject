using System.Net;
using System.Text.Json;
using RestSharp;
using NUnit.Framework;


namespace PawFolioQA.ApiTests.Tests;

/// <summary>
/// Smoke suite for the /productsList endpoint. This endpoint requires no
/// auth, so it's a good first target to prove the API client, base URL,
/// and CI wiring all work before layering on the auth-required endpoints
/// (verifyLogin, createAccount) in the next phase.
/// </summary>
[TestFixture]
[Category("Smoke")]
public class ProductsApiTests : BaseApiTest
{
    [Test]
    [Description("GET productsList returns 200 with a non-empty product catalog")]
    public async Task GetProductsList_Returns_Ok_With_Products()
    {
        var request = new RestRequest("productsList", Method.Get);

        var response = await Client.ExecuteAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Expected HTTP 200, got {response.StatusCode}. Body: {response.Content}");

        using var json = JsonDocument.Parse(response.Content!);
        var root = json.RootElement;

        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200));

        var products = root.GetProperty("products");
        Assert.That(products.GetArrayLength(), Is.GreaterThan(0), "Expected at least one product in the catalog");

        var firstProduct = products[0];
        Assert.Multiple(() =>
        {
            Assert.That(firstProduct.TryGetProperty("id", out _), Is.True);
            Assert.That(firstProduct.TryGetProperty("name", out _), Is.True);
            Assert.That(firstProduct.TryGetProperty("price", out _), Is.True);
            Assert.That(firstProduct.TryGetProperty("brand", out _), Is.True);
            Assert.That(firstProduct.TryGetProperty("category", out _), Is.True);
        });
    }

    [Test]
    [Description("POST to productsList (wrong verb) returns the API's documented 405-style error")]
    public async Task PostProductsList_Returns_MethodNotSupportedMessage()
    {
        // automationexercise.com's API returns HTTP 200 with responseCode 405
        // in the body rather than a true HTTP 405 - this test documents that
        // real (slightly unusual) contract rather than assuming REST convention.
        var request = new RestRequest("productsList", Method.Post);

        var response = await Client.ExecuteAsync(request);

        using var json = JsonDocument.Parse(response.Content!);
        var root = json.RootElement;

        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(405));
        Assert.That(root.GetProperty("message").GetString(),
            Does.Contain("not supported"));
    }
}
