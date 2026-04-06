namespace KnotBackend.users.Interfaces.ACL
{
    public record UserAdminAclProfile(
        int Id,
        string Display,
        string Username,
        string Icon
    );
}
