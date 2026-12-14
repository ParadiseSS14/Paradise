using System.Threading.Tasks;
using Robust.Shared.Network;

namespace Content.Server.Connection;

/// <summary>
/// Handles VPN whitelist for incoming connections.
/// </summary>
public sealed partial class ConnectionManager
{
    public async Task<bool> IsVpnWhitelisted(NetUserData data, ISawmill sawmill)
    {
        if (await _db.GetVpnWhitelistStatusAsync(data.UserId))
        {
            _sawmill.Verbose($"VPN whitelist check for {data.UserName} passed.");
            return true;
        }
        _sawmill.Verbose($"VPN whitelist check for {data.UserName} failed.");
        return false;
    }
}
