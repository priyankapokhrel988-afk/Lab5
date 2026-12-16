using System;

/// <summary>Thrown when a player tag is already registered.</summary>
public class DuplicatePlayerException : Exception
{
    public DuplicatePlayerException(string tag)
        : base("The tag " + tag + " is already registered.")
    { }
}

/// <summary>Thrown when a username is already taken.</summary>
public class DuplicateUserException : Exception
{
    public DuplicateUserException(string username)
        : base("The username " + username + " is already taken.")
    { }
}
