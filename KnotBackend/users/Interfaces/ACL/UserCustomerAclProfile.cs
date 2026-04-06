namespace KnotBackend.users.Interfaces.ACL
{
    public record UserCustomerAclProfile(
        int Id,
        string Display,
        string Username,
        string Icon
    );
}