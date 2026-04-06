using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record UserSummaryResource(
        int UserId,
        string Username,
        string Icon
    );
}