using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FeatureFlags.Integration;

/// <summary>
/// The application starts with its real pipeline, in memory. This catches a broken
/// registration or configuration, which the compiler accepts.
/// </summary>
public sealed class HostTests(WebApplicationFactory<Program> api)
    : IClassFixture<WebApplicationFactory<Program>>
{
    // Docker, the deploy and CI wait on this address. No database is configured here, so
    // this also keeps liveness independent of one.
    [Fact]
    public async Task Answers_the_liveness_check()
    {
        using var client = api.CreateClient();

        using var response = await client.GetAsync("/health/live", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // A path under the API that does not exist must stay a 404, and never be answered
    // by the files of the page, which the same process will serve later.
    [Fact]
    public async Task Answers_an_unknown_api_path_with_not_found()
    {
        using var client = api.CreateClient();

        using var response = await client.GetAsync("/api/v1/unknown", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
