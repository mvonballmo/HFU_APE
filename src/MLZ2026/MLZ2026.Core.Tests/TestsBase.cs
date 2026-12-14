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
        return new ServiceCollection()
            .AddTestCore()
            .AddSingleton<IDialogService>(_testDialogService)
            .AddSingleton<INetworkDetector>(_testNetworkDetector)
            .AddSingleton(new DatabaseServiceSettings() { Filename = "test.db" });
    }

    protected record TestMessage(string Title, string Description, string Accept, string Cancel);
    
    protected class TestDialogService : IDialogService
    {
        public IList<TestMessage> Messages { get; } = [];
        
        public string LastMessage => Messages.Count == 0 ? string.Empty : Messages.Last().Description;
        
        public Task Show(string title, string description, string cancel)
        {
            Messages.Add(new TestMessage(title, description, string.Empty, cancel));

            return Task.CompletedTask;
        }

        public Task<bool> Ask(string title, string description, string accept, string cancel)
        {
            Messages.Add(new TestMessage(title, description, accept, cancel));

            return Task.FromResult(true);
        }
    }

    protected class TestNetworkConnectivity : INetworkDetector
    {
        public NetworkAccess NetworkAccess { get; set; } = NetworkAccess.Internet;

        public event EventHandler<ConnectivityChangedEventArgs>? ConnectivityChanged;
    }
}