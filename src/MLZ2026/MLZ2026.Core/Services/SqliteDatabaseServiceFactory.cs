namespace MLZ2026.Core.Services;

public class SqliteDatabaseServiceFactory : IDatabaseServiceFactory
{
    public async Task<IDatabaseService> CreateService()
    {
        var result = new SqliteDatabaseService(new DatabaseServiceSettings());

        await result.EnsureTablesExist();

        return result;
    }
}