namespace FeatureFlags.Api;

/// <summary>
/// Asks the API running in the same container whether it is alive. The runtime image has no
/// HTTP client program, and installing one would only serve the health check.
/// </summary>
internal static class LivenessProbe
{
    /// <summary>The port the image listens on (ASPNETCORE_HTTP_PORTS in the Dockerfile).</summary>
    private const string Address = "http://127.0.0.1:4331/health/live";

    /// <summary>Returns the exit code Docker reads: 0 when alive, 1 otherwise.</summary>
    internal static async Task<int> RunAsync()
    {
        // A proxy set in the environment must not receive a call to the container itself.
        using var client = new HttpClient(new HttpClientHandler { UseProxy = false })
        {
            Timeout = TimeSpan.FromSeconds(3),
        };

        try
        {
            using var response = await client.GetAsync(new Uri(Address));
            if (response.IsSuccessStatusCode)
            {
                return 0;
            }

            await Console.Error.WriteLineAsync(FormattableString.Invariant($"Liveness returned HTTP {(int)response.StatusCode}."));
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            await Console.Error.WriteLineAsync($"Liveness probe failed ({error.GetType().Name}).");
        }

        return 1;
    }
}
