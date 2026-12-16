using System;
using System.Collections.Generic;

/// <summary>
/// Sign up, log in and profile changes. Stores users in users.json.
/// </summary>
public class AuthService
{
    private List<User> users;
    private JsonRepository<User> repository;

    public AuthService(JsonRepository<User> repository)
    {
        this.repository = repository;
        users = repository.Load();
    }

    public bool HasUsers
    {
        get { return users.Count > 0; }
    }

    public User FindUser(string username)
    {
        foreach (User u in users)
        {
            if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                return u;
        }
        return null;
    }

    // ------------------------------------------------------------ Task 2
    /// <summary>
    /// Creates a new account. The first account becomes Admin; every other account is Staff.
    /// </summary>
    public User SignUp(string username, string displayName, string email, string password)
    {
        return null;   // TODO (Task 2)
    }

    /// <summary>
    /// Returns the user if the username and password are right, otherwise null.
    /// </summary>
    public User LogIn(string username, string password)
    {
        return null;   // TODO (Task 2)
    }

    // ------------------------------------------------------------ Profile
    public void UpdateProfile(User user, string displayName, string email)
    {
        user.DisplayName = displayName;
        user.Email = email;
        repository.Save(users);
        Logger.GetInstance().Log("Updated profile.");
    }

    // ------------------------------------------------------------ Task 3
    /// <summary>
    /// Changes the password if currentPassword is right. Returns false if it is wrong.
    /// </summary>
    public bool ChangePassword(User user, string currentPassword, string newPassword)
    {
        return false;   // TODO (Task 3)
    }
}
