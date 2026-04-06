using System;
using System.Linq;
using System.Security.Claims;

namespace KnotBackend.shared.Infrastructure.Authentication;

public static class ClaimsPrincipalJwtExtensions
{
    public static int GetUserIdFromJwt(this ClaimsPrincipal principal)
    {
        var idClaim = principal.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Sid ||
                c.Type == "sid" ||
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == "id")?.Value
            ?? principal.FindFirstValue(ClaimTypes.Sid)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(idClaim) || !int.TryParse(idClaim, out var userId))
        {
            throw new UnauthorizedAccessException("User ID claim is missing from token.");
        }

        return userId;
    }
}
