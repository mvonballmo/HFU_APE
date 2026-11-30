using MLZ2026.Core.Services;

namespace MLZ2026.Core.Tests;

public class DatabaseTestsBase : TestsBase
{
    protected async Task<IDatabaseService> CreateDatabaseService()
    {
        return await CreateService<IDatabaseServiceFactory>().CreateService();
    }
}