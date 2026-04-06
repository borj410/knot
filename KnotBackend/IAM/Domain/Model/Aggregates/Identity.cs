namespace KnotBackend.IAM.Domain.Model.Aggregates;
using KnotBackend.IAM.Domain.Model.ValueObjects;

/// <summary>
/// Represents an authentication identity for user access control.
/// </summary>
public class Identity
{
    public int Id { get; private set; } 
    
    /// <summary>
    /// Gets or sets the associated user identifier.
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Gets or sets the unique username for this identity.
    /// </summary>
    public string UserName { get; set; }
    
    /// <summary>
    /// Gets or sets the hashed password for authentication.
    /// </summary>
    public PasswordHash HashedPassword { get; set; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Identity"/> class for persistence.
    /// </summary>
    protected Identity() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Identity"/> class.
    /// </summary>
    /// <param name="userid">The user identifier.</param>
    /// <param name="username">The unique username.</param>
    /// <param name="hashedPassword">The pre-hashed password string.</param>
    public Identity(int userid, string username, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 6 || username.Length > 20)
        {
            throw new ArgumentException("Username must be between 6 and 20 characters.");
        }
        
        if (string.IsNullOrWhiteSpace(hashedPassword) || hashedPassword.Length < 8 || hashedPassword.Length > 20)
        {
            throw new ArgumentException("Password must be between 8 and 20 characters.");
        }
        
        UserId = userid;
        UserName = username;
        HashedPassword = new PasswordHash(hashedPassword);
    }

    /// <summary>
    /// Updates the core identity properties.
    /// </summary>
    /// <param name="username">The new username.</param>
    /// <param name="hashedPassword">The new hashed password.</param>
    protected void UpdateIdentity(string username, string hashedPassword)
    {
        UserName = username;
        HashedPassword = new PasswordHash(hashedPassword);
    }
    
    /// <summary>
    /// Verifies if the provided plain text password matches the stored hash.
    /// </summary>
    /// <param name="plainTextPassword">The password to verify.</param>
    /// <returns>True if the password matches; otherwise, false.</returns>
    public bool VerifyPassword(string plainTextPassword)
    {
        if (HashedPassword == null) return false;
        return HashedPassword.Matches(plainTextPassword);
    }
    
    /// <summary>
    /// Updates the username with validation.
    /// </summary>
    /// <param name="newUsername">The new username to set.</param>
    public void UpdateUsername(string newUsername)
    {
        if (string.IsNullOrWhiteSpace(newUsername) || newUsername.Length < 6 || newUsername.Length > 20)
        {
            throw new ArgumentException("Username must be between 6 and 20 characters.");
        }
        UserName = newUsername;
    }
    
    /// <summary>
    /// Updates the password after verifying the current one.
    /// </summary>
    /// <param name="currentPassword">The existing password for verification.</param>
    /// <param name="newPassword">The new password to hash and store.</param>
    public void UpdatePassword(string currentPassword, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8 || newPassword.Length > 20)
        {
            throw new ArgumentException("Password must be between 8 and 20 characters.");
        }

        if (!VerifyPassword(currentPassword))
            throw new ArgumentException("Current password is not correct.");
        
        HashedPassword = new PasswordHash(newPassword);
    }
}