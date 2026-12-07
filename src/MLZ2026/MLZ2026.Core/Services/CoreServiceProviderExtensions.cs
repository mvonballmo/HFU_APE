using MLZ2026.Core.ViewModels;
using MLZ2026.Core.Views;

namespace MLZ2026.Core.Services;

public static class CoreServiceProviderExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection serviceCollection)
    {
        return serviceCollection
            .AddSingleton<IDatabaseServiceFactory, SqliteDatabaseServiceFactory>()
            .AddSingleton<IExternalDataService, ExternalDataService>()
            .AddSingleton<INetworkDetector, NetworkDetector>()
            .AddSingleton<IAppService, AppService>()
            .AddSingleton<DatabaseServiceSettings>()
            .AddSingleton<TodoItemListViewModel>()
            .AddTransient<TodoItemListPage>()
            .AddTransient<DetailPage>()
            .AddTransient<DetailViewModel>()
            .AddHttpClient();
    }
}