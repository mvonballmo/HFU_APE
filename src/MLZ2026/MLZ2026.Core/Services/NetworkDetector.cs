namespace MLZ2026.Core.Services;

public class NetworkDetector : INetworkDetector
{
    public NetworkAccess NetworkAccess => Connectivity.NetworkAccess;
}