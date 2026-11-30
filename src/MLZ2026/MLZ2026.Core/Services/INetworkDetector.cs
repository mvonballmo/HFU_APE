namespace MLZ2026.Core.Services;

public interface INetworkDetector
{
    NetworkAccess NetworkAccess { get; }
    event EventHandler<ConnectivityChangedEventArgs> ConnectivityChanged;
}