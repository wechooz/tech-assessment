using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WeChooz.TechAssessment.Web.Admin;
using WeChooz.TechAssessment.Web.Admin.Dto;

namespace WeChooz.TechAssessment.Tests;

public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:formation", "Server=localhost;Database=fake;Trusted_Connection=True;");
        builder.UseSetting("ConnectionStrings:cache", "localhost:6379");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["ConnectionStrings:formation"] = "Server=localhost;Database=fake;Trusted_Connection=True;",
                ["ConnectionStrings:cache"] = "localhost:6379"
            };

            configurationBuilder.AddInMemoryCollection(settings);
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbConnection>();
            services.RemoveAll<IDbConnection>();
            services.AddScoped<DbConnection, FakeDbConnection>();
            services.AddScoped<IDbConnection>(sp => sp.GetRequiredService<DbConnection>());

            services.RemoveAll<IParticipantAdminService>();
            services.AddSingleton<IParticipantAdminService, StubParticipantAdminService>();
        });
    }
}

internal sealed class FakeDbConnection : DbConnection
{
    private ConnectionState _state = ConnectionState.Closed;
    private string _connectionString = string.Empty;

#pragma warning disable CS8765
    public override string ConnectionString
    {
        get => _connectionString;
        [param: AllowNull]
        set => _connectionString = value ?? string.Empty;
    }
#pragma warning restore CS8765
    public override string Database => "Fake";
    public override string DataSource => "Fake";
    public override string ServerVersion => "1.0";
    public override ConnectionState State => _state;

    public override void ChangeDatabase([DisallowNull] string databaseName) => throw new NotSupportedException();

    public override void Close() => _state = ConnectionState.Closed;

    public override void Open() => _state = ConnectionState.Open;

    protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) => throw new NotSupportedException();

    protected override DbCommand CreateDbCommand() => throw new NotSupportedException();

    public override Task OpenAsync(CancellationToken cancellationToken)
    {
        _state = ConnectionState.Open;
        return Task.CompletedTask;
    }
}

internal sealed class StubParticipantAdminService : IParticipantAdminService
{
    private ParticipantAdminDetail _detail = new(
        1,
        "Alice",
        "Martin",
        "alice@example.com",
        "ACME",
        "Note",
        DateTime.UtcNow.AddDays(-10),
        DateTime.UtcNow.AddDays(-1),
        2,
        DateTime.UtcNow.AddDays(5),
        "Session test",
        new List<ParticipantEnrollmentHistoryItem>
        {
            new ParticipantEnrollmentHistoryItem(1, "Session test", DateTime.UtcNow.AddDays(5), "distance")
        });

    public Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<ParticipantAdminListItem> participants = [ToListItem(_detail)];
        return Task.FromResult(participants);
    }

    public Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        return Task.FromResult(id == _detail.Id ? _detail : null);
    }

    public Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken)
    {
        if (id != _detail.Id)
        {
            return Task.FromResult(false);
        }

        _detail = _detail with { AdminNote = note, UpdatedAt = DateTime.UtcNow };
        return Task.FromResult(true);
    }

    private static ParticipantAdminListItem ToListItem(ParticipantAdminDetail detail) =>
        new(
            detail.Id,
            detail.FirstName,
            detail.LastName,
            detail.Email,
            detail.CompanyName,
            detail.AdminNote,
            detail.CreatedAt,
            detail.UpdatedAt,
            detail.EnrollmentCount,
            detail.LastSessionStartDate,
            detail.LastSessionTitle);
}
