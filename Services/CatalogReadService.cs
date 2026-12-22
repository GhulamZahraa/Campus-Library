using Dapper;
using System.Data;

namespace CampusLib.Services;

public class CatalogReadService : ICatalogReadService
{
    private readonly IDbConnection _connection;

    public CatalogReadService(IDbConnection connection) => _connection = connection;

    public async Task<int> GetTotalBookTitlesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Books;";
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        return await _connection.QuerySingleAsync<int>(command);
    }

    public async Task<int> GetDepartmentCountAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Departments;";
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        return await _connection.QuerySingleAsync<int>(command);
    }

    public async Task<int> GetAvailableCopiesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COALESCE(SUM(AvailableCopies), 0) FROM dbo.Books;";
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        return await _connection.QuerySingleAsync<int>(command);
    }
}
