using System.ComponentModel.DataAnnotations;

namespace KnotBackend.forums.Interfaces.REST.Resources
{

    public record JoinForumResource(
        [Required(ErrorMessage = "EmptyField")]
        int ForumId
    );
}