using System;
using System.Text.Json.Serialization;

/// <summary>
/// A staff account. The password itself is never stored: only a salted hash.
/// </summary>
public class User
{
    public string Username { get; set; }
    public string DisplayName { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }            // "Admin" or "Staff"
    public string Salt { get; set; }
    public string PasswordHash { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? LastLogin { get; set; }

    [JsonIgnore]
    public bool IsAdmin
    {
        get { return Role == "Admin"; }
    }
}
