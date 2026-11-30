namespace MLZ2026.Core.Services;

public interface IDatabaseServiceFactory
{
    Task<IDatabaseService> CreateService();
}