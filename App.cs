using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

/// <summary>
/// Welcome screen (log in and sign up), Main Menu, Reports, Profile and Backup screens. Complete.
/// </summary>
public class App
{
    private const int MaxLoginAttempts = 3;

    private AuthService auth;
    private PlayerManager players;
    private PlayerScreens playerScreens;
    private ReportService reports;
    private BackupService backups;
    private User currentUser;

    public App(AuthService auth, PlayerManager players, ReportService reports, BackupService backups)
    {
        this.auth = auth;
        this.players = players;
        this.reports = reports;
        this.backups = backups;
        playerScreens = new PlayerScreens(players);
    }

    // ------------------------------------------------------------ Welcome
    public void Run()
    {
        Logger.GetInstance().Log("Program started.");
        bool running = true;
        while (running)
        {
            ConsoleUI.ShowHeader("Welcome");
            if (!auth.HasUsers)
                ConsoleUI.ShowWarning("No accounts yet. The first account you create becomes the Admin.");
            ConsoleUI.ShowMenu(new string[] { "1. Log in", "2. Sign up", "0. Exit" });
            switch (InputValidator.ReadMenuChoice(2))
            {
                case 1:
                    LogInScreen();
                    break;
                case 2:
                    SignUpScreen();
                    break;
                case 0:
                    if (InputValidator.ReadYesNo("Are you sure you want to exit?"))
                        running = false;
                    break;
            }
            if (currentUser != null)
                ShowMainMenu();
        }
        Logger.GetInstance().Log("Program finished.");
        ConsoleUI.ShowSuccess("Goodbye!");
    }

    private void SignUpScreen()
    {
        ConsoleUI.ShowHeader("Welcome > Sign up");
        string username = InputValidator.ReadIdentifier("Username (3-15 letters, digits or _): ", "Username");
        if (auth.FindUser(username) != null)
        {
            ConsoleUI.ShowError("The username " + username + " is already taken.");
            ConsoleUI.Pause();
            return;
        }
        string displayName = InputValidator.ReadName("Display name: ");
        string email = InputValidator.ReadEmail("Email: ");
        string password = InputValidator.ReadNewPassword();
        try
        {
            User user = auth.SignUp(username, displayName, email, password);
            if (user == null)
                ConsoleUI.ShowWarning("Sign up is not built yet (Task 2).");
            else
                ConsoleUI.ShowSuccess("Account created. You are " + (user.IsAdmin ? "the Admin" : "a Staff member") +
                                      ". Please log in.");
        }
        catch (DuplicateUserException ex)
        {
            ConsoleUI.ShowError(ex.Message);
        }
        ConsoleUI.Pause();
    }

    private void LogInScreen()
    {
        ConsoleUI.ShowHeader("Welcome > Log in");
        for (int attempt = 1; attempt <= MaxLoginAttempts; attempt++)
        {
            string username = InputValidator.ReadRequiredText("Username: ", 15);
            string password = InputValidator.ReadPassword("Password: ");
            User user = auth.LogIn(username, password);
            if (user != null)
            {
                currentUser = user;
                Logger.GetInstance().CurrentUser = user.Username;
                Logger.GetInstance().Log("Logged in.");
                ConsoleUI.StatusText = user.DisplayName + " (" + user.Role + ")";
                return;
            }
            int left = MaxLoginAttempts - attempt;
            // The same message for a wrong username or a wrong password, so attackers learn nothing
            ConsoleUI.ShowError("Username or password is incorrect." + (left > 0 ? " Attempts left: " + left + "." : ""));
        }
        ConsoleUI.ShowError("Too many failed attempts. Returning to the Welcome screen.");
        ConsoleUI.Pause();
    }

    // ------------------------------------------------------------ Main Menu
    private void ShowMainMenu()
    {
        while (currentUser != null)
        {
            ConsoleUI.ShowHeader("Main Menu");
            List<string> options = new List<string> { "1. Players", "2. Reports and export", "3. My profile" };
            if (currentUser.IsAdmin)
                options.Add("4. Backup and restore (Admin)");
            options.Add("0. Log out");
            ConsoleUI.ShowMenu(options.ToArray());

            switch (InputValidator.ReadMenuChoice(currentUser.IsAdmin ? 4 : 3))
            {
                case 1:
                    playerScreens.ShowPlayersMenu();
                    break;
                case 2:
                    ShowReportsMenu();
                    break;
                case 3:
                    ShowProfileMenu();
                    break;
                case 4:
                    ShowBackupMenu();
                    break;
                case 0:
                    if (InputValidator.ReadYesNo("Log out?"))
                    {
                        Logger.GetInstance().Log("Logged out.");
                        Logger.GetInstance().CurrentUser = null;
                        ConsoleUI.StatusText = null;
                        currentUser = null;
                    }
                    break;
            }
        }
    }

    // ------------------------------------------------------------ Reports and export
    private void ShowReportsMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Reports and export");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Export players to Excel (CSV)",
                "2. Summary report (TXT)",
                "0. Back to Main Menu"
            });
            switch (InputValidator.ReadMenuChoice(2))
            {
                case 1:
                    ExportFile(true);
                    break;
                case 2:
                    ExportFile(false);
                    break;
                case 0:
                    back = true;
                    break;
            }
        }
    }

    /// <summary>Creates the CSV (csv = true) or the TXT summary, then offers to open it.</summary>
    private void ExportFile(bool csv)
    {
        ConsoleUI.ShowHeader("Main Menu > Reports and export");
        try
        {
            string path;
            if (csv)
                path = reports.ExportPlayersCsv(players.GetSorted("Leaderboard (points)"));
            else
                path = reports.ExportSummaryTxt(players, currentUser);
            ConsoleUI.ShowSuccess("Saved " + Path.GetFullPath(path));
            if (InputValidator.ReadYesNo("Open the file now?"))
                Process.Start(Path.GetFullPath(path));   // opens in Excel or Notepad
        }
        catch (IOException ex)
        {
            ConsoleUI.ShowError("Could not save the file. Is it open in Excel? " + ex.Message);
        }
        catch (Win32Exception)
        {
            ConsoleUI.ShowWarning("No program is set up to open this file type.");
        }
        ConsoleUI.Pause();
    }

    // ------------------------------------------------------------ Profile
    private void ShowProfileMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > My profile");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. View my profile",
                "2. Edit display name and email",
                "3. Change password",
                "0. Back to Main Menu"
            });
            switch (InputValidator.ReadMenuChoice(3))
            {
                case 1:
                    ViewProfile();
                    break;
                case 2:
                    EditProfile();
                    break;
                case 3:
                    ChangePassword();
                    break;
                case 0:
                    back = true;
                    break;
            }
        }
    }

    private void ViewProfile()
    {
        ConsoleUI.ShowHeader("Main Menu > My profile > View");
        Console.WriteLine("  Username:      " + currentUser.Username);
        Console.WriteLine("  Display name:  " + currentUser.DisplayName);
        Console.WriteLine("  Email:         " + currentUser.Email);
        Console.WriteLine("  Role:          " + currentUser.Role);
        Console.WriteLine("  Account since: " + currentUser.CreatedOn.ToString("yyyy-MM-dd"));
        ConsoleUI.Pause();
    }

    private void EditProfile()
    {
        ConsoleUI.ShowHeader("Main Menu > My profile > Edit");
        Console.WriteLine("Current display name: " + currentUser.DisplayName);
        Console.WriteLine("Current email:        " + currentUser.Email);
        Console.WriteLine();
        string displayName = InputValidator.ReadName("New display name: ");
        string email = InputValidator.ReadEmail("New email: ");
        if (InputValidator.ReadYesNo("Save these changes?"))
        {
            auth.UpdateProfile(currentUser, displayName, email);
            ConsoleUI.StatusText = currentUser.DisplayName + " (" + currentUser.Role + ")";
            ConsoleUI.ShowSuccess("Profile updated.");
        }
        else
        {
            ConsoleUI.ShowWarning("Nothing was changed.");
        }
        ConsoleUI.Pause();
    }

    private void ChangePassword()
    {
        ConsoleUI.ShowHeader("Main Menu > My profile > Change password");
        string current = InputValidator.ReadPassword("Current password: ");
        string newPassword = InputValidator.ReadNewPassword();
        if (newPassword == current)
            ConsoleUI.ShowError("The new password must be different from the current one.");
        else if (auth.ChangePassword(currentUser, current, newPassword))
            ConsoleUI.ShowSuccess("Password changed.");
        else
            ConsoleUI.ShowError("Current password is incorrect. Nothing was changed.");
        ConsoleUI.Pause();
    }

    // ------------------------------------------------------------ Backup and restore (Admin only)
    private void ShowBackupMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Backup and restore");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Create a backup",
                "2. Restore from a backup",
                "0. Back to Main Menu"
            });
            switch (InputValidator.ReadMenuChoice(2))
            {
                case 1:
                    CreateBackup();
                    break;
                case 2:
                    RestoreBackup();
                    break;
                case 0:
                    back = true;
                    break;
            }
        }
    }

    private void CreateBackup()
    {
        ConsoleUI.ShowHeader("Main Menu > Backup and restore > Create");
        try
        {
            string path = backups.CreateBackup();
            if (path == null)
                ConsoleUI.ShowWarning("Backups are not built yet (Task 5).");
            else
                ConsoleUI.ShowSuccess("Backup saved: " + path);
        }
        catch (IOException ex)
        {
            ConsoleUI.ShowError("Could not create the backup: " + ex.Message);
        }
        ConsoleUI.Pause();
    }

    private void RestoreBackup()
    {
        ConsoleUI.ShowHeader("Main Menu > Backup and restore > Restore");
        List<string> files = backups.ListBackups();
        if (files.Count == 0)
        {
            ConsoleUI.ShowWarning("There are no backups yet.");
            ConsoleUI.Pause();
            return;
        }
        string[] names = new string[files.Count];
        for (int i = 0; i < files.Count; i++)
            names[i] = Path.GetFileName(files[i]);
        string chosen = InputValidator.ReadChoiceFromList("Backups (newest first):", names);
        string chosenPath = files[Array.IndexOf(names, chosen)];

        if (!InputValidator.ReadYesNo("Replace ALL current player data with " + chosen + "?"))
        {
            ConsoleUI.ShowWarning("Nothing was restored.");
        }
        else if (backups.Restore(chosenPath))
        {
            players.Reload();
            ConsoleUI.ShowSuccess("Restored. " + players.Count + " players loaded.");
        }
        else
        {
            ConsoleUI.ShowError("That backup is not valid. Nothing was restored.");
        }
        ConsoleUI.Pause();
    }
}
