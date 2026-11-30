namespace MLZ2026.Core.Services;

public interface IAppService
{
    public Task SeedIfEmpty();

    public Task DeleteAll();
}