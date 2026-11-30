namespace MLZ2026.Core.Services;

public class NetworkDetector : INetworkDetector
{
    public NetworkAccess NetworkAccess => Connectivity.NetworkAccess;
    
    public event EventHandler<ConnectivityChangedEventArgs> ConnectivityChanged
    {
        add => Connectivity.ConnectivityChanged += value;
        remove => Connectivity.ConnectivityChanged -= value;
    }

}