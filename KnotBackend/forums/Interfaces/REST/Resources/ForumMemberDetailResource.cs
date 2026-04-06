using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record ForumMembersDetailsResource(
        int ForumId,
        UserSummaryResource Owner,
        IEnumerable<UserSummaryResource> Members
    );
}