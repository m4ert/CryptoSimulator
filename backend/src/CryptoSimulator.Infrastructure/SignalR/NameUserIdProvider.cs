using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CryptoSimulator.Infrastructure.SignalR;

public class NameUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        // Try to get "sub" claim (standard JWT subject)
        var sub = connection.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!string.IsNullOrEmpty(sub))
        {
            return sub;
        }

        // Fallback to NameIdentifier
        return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
