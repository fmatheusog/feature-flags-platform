using Npgsql;

namespace FeatureFlags.Integration;

/// <summary>
/// What the database itself allows each role to do, with plain SQL (ADR 0003 and 0004).
/// Isolation between organizations will rest on these limits: a role that owns tables or
/// bypasses row-level security would not be held by any policy.
///
/// Needs `docker compose up db --wait`.
/// </summary>
public sealed class DatabaseRoleTests
{
    /// <summary>PostgreSQL's code for "insufficient privilege".</summary>
    private const string Denied = "42501";

    // Neither role may have a power that goes around permissions or policies.
    [Theory]
    [InlineData("flags_owner")]
    [InlineData("flags_app")]
    public async Task Role_has_no_elevated_attribute(string role)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var connection = await OpenAsync(role, cancellationToken);

        await using var command = new NpgsqlCommand(
            "SELECT rolsuper OR rolcreatedb OR rolcreaterole OR rolbypassrls OR rolreplication FROM pg_roles WHERE rolname = current_user",
            connection);

        Assert.Equal(false, await command.ExecuteScalarAsync(cancellationToken));
    }

    // The running API must not be able to change the schema, not even temporarily.
    [Theory]
    [InlineData("CREATE TABLE public.intruder (id int)")]
    [InlineData("CREATE TEMPORARY TABLE intruder (id int)")]
    [InlineData("CREATE SCHEMA intruder")]
    public async Task Application_cannot_create(string statement)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var connection = await OpenAsync("flags_app", cancellationToken);
        await using var command = new NpgsqlCommand(statement, connection);

        var error = await Assert.ThrowsAsync<PostgresException>(() => command.ExecuteNonQueryAsync(cancellationToken));

        Assert.Equal(Denied, error.SqlState);
    }

    // The counterpart of the test above: migrations run as this role and need to create.
    // The transaction is never committed, so nothing stays in the database.
    [Fact]
    public async Task Owner_can_create_a_table()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var connection = await OpenAsync("flags_owner", cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("CREATE TABLE public.probe (id int)", connection, transaction);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Connects to the Compose database as one of the two roles. The fallback passwords are
    /// the public local defaults of compose.yaml, so a clean clone needs no setup.
    /// </summary>
    private static async Task<NpgsqlConnection> OpenAsync(string role, CancellationToken cancellationToken)
    {
        var (variable, localDefault) = role == "flags_owner"
            ? ("FLAGS_OWNER_PASSWORD", "local-flags-owner")
            : ("FLAGS_APP_PASSWORD", "local-flags-app");

        var settings = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = 4332,
            Database = "feature_flags",
            Username = role,
            Password = Environment.GetEnvironmentVariable(variable) ?? localDefault,
        };

        var connection = new NpgsqlConnection(settings.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
