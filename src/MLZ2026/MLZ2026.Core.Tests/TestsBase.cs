using MLZ2026.Core.Services;

namespace MLZ2026.Core.Tests;

public class TestsBase
{
    protected readonly TestDialogService _testDialogService = new();
    protected readonly TestNetworkConnectivity _testNetworkDetector = new();

    protected T CreateService<T>() 
        where T : notnull
    {
        return CreateServiceProvider().GetRequiredService<T>();
    }

    protected ServiceProvider CreateServiceProvider()
    {
        return CreateServiceCollection()
            .BuildServiceProvider();
    }
    
    protected IServiceCollection CreateServiceCollection()
    {
        _testNetworkDetector.NetworkAccess = NetworkAccess.Internet;
        _testDialogService.LastMessage = string.Empty;

        return new ServiceCollection()
            .AddTestCore()
            .AddSingleton<IDialogService>(_testDialogService)
            .AddSingleton<INetworkDetector>(_testNetworkDetector)
            .AddSingleton(new DatabaseServiceSettings() { Filename = "test.db" });
    }

    protected class TestDialogService : IDialogService
    {
        public string LastMessage { get; set; } = string.Empty;
        
        public Task Show(string title, string description, string cancel)
        {
            LastMessage = description;

            return Task.CompletedTask;
        }

        public Task<bool> Ask(string title, string description, string accept, string cancel)
        {
            LastMessage = description;

            return Task.FromResult(true);
        }
    }

    protected class TestNetworkConnectivity : INetworkDetector
    {
        public NetworkAccess NetworkAccess { get; set; } = NetworkAccess.Internet;

        public event EventHandler<ConnectivityChangedEventArgs>? ConnectivityChanged;
    }
}