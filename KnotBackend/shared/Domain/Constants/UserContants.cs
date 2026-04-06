namespace KnotBackend.shared.Domain.Constants;

public static class UserConstants
{
    // Deleted User Constants
    public const int DeletedUserId = 2;
    public const string DeletedUsername = "[deleted]";
    public const string DeletedUserDisplay = "[Deleted User]";
    public const string DeletedUserEmail = "deleted@knot.com";
    public const string DeletedUserIcon = "";
    public const string DeletedUserPhrase = "[This user has been deleted]";

    // Default Admin User Constants
    public const int DefaultAdminUserId = 1;
    public const string DefaultAdminUsername = "admin_default";
    public const string DefaultAdminPassword = "Admin@1234";
    public const string DefaultAdminEmail = "admin@knot.com";
    public const string DefaultAdminDisplay = "Knot Administrator";
    public const string DefaultAdminSecurityPin = "0000";
    public const bool DefaultAdminAccess = true;

    // Validation Constants
    public const int UsernameMinLength = 6;
    public const int UsernameMaxLength = 20;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 20;
}