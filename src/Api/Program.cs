// Entry point of the platform's only process (ADR 0002). It maps no route yet: each one
// arrives with the feature that needs it. It exists now so that CI builds and starts it
// from the first change.
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Run();
