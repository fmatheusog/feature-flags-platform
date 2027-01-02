// Entry point of the platform's only process (ADR 0002). It puts the parts together.
using FeatureFlags.Api;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

// The same program is the health probe of its container, so the image needs no other tool.
if (args is ["--check-live"]) return await LivenessProbe.RunAsync();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();

var app = builder.Build();

// Liveness says only that the process answers. It runs no check on purpose: a database
// that is down must not make Docker treat a working process as broken.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });

app.Run();
return 0;
