using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Reads input and keeps asking until it is valid. Nothing here can crash.
/// </summary>
public static class InputValidator
{
    public static string CheckPasswordStrength(string password)
    {
        // Check password length
        if (password.Length < 8)
        {
            return "Password must be at least 8 characters long.";
        }

        bool hasSpace = false;
        bool hasLetter = false;
        bool hasDigit = false;

        // Check each character in the password
        foreach (char ch in password)
        {
            if (char.IsWhiteSpace(ch))
            {
                hasSpace = true;
            }

            if (char.IsLetter(ch))
            {
                hasLetter = true;
            }

            if (char.IsDigit(ch))
            {
                hasDigit = true;
            }
        }

        // Return error messages in the required order
        if (hasSpace)
        {
            return "Password cannot contain spaces.";
        }

        if (!hasLetter)
        {
            return "Password must contain at least one letter.";
        }

        if (!hasDigit)
        {
            return "Password must contain at least one digit.";
        }

        // Password is valid
        return null;
    }
    /// <summary>Reads a password and shows * for each character.</summary>
    public static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        StringBuilder password = new StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write("*");
            }
        }
    }

    /// <summary>Asks for a new password twice and checks it with CheckPasswordStrength().</summary>
    public static string ReadNewPassword()
    {
        while (true)
        {
            string password = ReadPassword("New password (8+ characters, letters and digits): ");
            string problem = CheckPasswordStrength(password);
            if (problem != null)
            {
                ConsoleUI.ShowError(problem);
                continue;
            }
            string confirm = ReadPassword("Confirm new password: ");
            if (confirm != password)
            {
                ConsoleUI.ShowError("The passwords do not match. Please try again.");
                continue;
            }
            return password;
        }
    }

    // ------------------------------------------------------------ Numbers, text and dates (given)
    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            int value;
            if (!int.TryParse(input, out value))
                ConsoleUI.ShowError("Please enter a whole number.");
            else if (value < min || value > max)
                ConsoleUI.ShowError("Please enter a number from " + min + " to " + max + ".");
            else
                return value;
        }
    }

    /// <summary>Reads a decimal number such as 1.5 (always with a dot).</summary>
    public static double ReadDoubleInRange(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            double value;
            if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                ConsoleUI.ShowError("Please enter a number, for example 1.5");
            else if (value < min || value > max)
                ConsoleUI.ShowError("Please enter a number from " + min.ToString(CultureInfo.InvariantCulture) +
                                    " to " + max.ToString(CultureInfo.InvariantCulture) + ".");
            else
                return value;
        }
    }

    public static int ReadMenuChoice(int maxOption)
    {
        return ReadIntInRange("Choose an option (0-" + maxOption + "): ", 0, maxOption);
    }

    public static string ReadRequiredText(string prompt, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input.Length == 0)
                ConsoleUI.ShowError("This cannot be empty.");
            else if (input.Length > maxLength)
                ConsoleUI.ShowError("Please use " + maxLength + " characters or fewer.");
            else
                return input;
        }
    }

    /// <summary>Usernames and tags: 3 to 15 letters, digits or _.</summary>
    public static string ReadIdentifier(string prompt, string fieldName)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input.Length == 0)
                ConsoleUI.ShowError(fieldName + " is required.");
            else if (input.Length < 3 || input.Length > 15)
                ConsoleUI.ShowError(fieldName + " must be 3 to 15 characters long.");
            else if (!Regex.IsMatch(input, "^[A-Za-z0-9_]+$"))
                ConsoleUI.ShowError(fieldName + " can only use letters, digits and _ (no spaces).");
            else
                return input;
        }
    }

    /// <summary>People's names: 2 to 30 characters; letters, spaces and . , ' - "</summary>
    public static string ReadName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input.Length < 2 || input.Length > 30)
                ConsoleUI.ShowError("Name must be 2 to 30 characters long.");
            else if (!Regex.IsMatch(input, "^[A-Za-z .,'\"-]+$"))
                ConsoleUI.ShowError("Name can only use letters, spaces and . , ' - \" characters.");
            else
                return input;
        }
    }

    public static string ReadEmail(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input.Length == 0)
                ConsoleUI.ShowError("Email is required.");
            else if (input.Length > 50)
                ConsoleUI.ShowError("Email must be 50 characters or fewer.");
            else if (!Regex.IsMatch(input, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                ConsoleUI.ShowError("Please enter a valid email, for example ram@example.com.");
            else
                return input;
        }
    }

    public static DateTime ReadDateInRange(string prompt, DateTime min, DateTime max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            DateTime value;
            if (!DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out value))
                ConsoleUI.ShowError("Please enter a real date as yyyy-MM-dd, for example 2026-12-05.");
            else if (value < min.Date || value > max.Date)
                ConsoleUI.ShowError("Please enter a date from " + min.ToString("yyyy-MM-dd") + " to " +
                                    max.ToString("yyyy-MM-dd") + ".");
            else
                return value;
        }
    }

    public static bool ReadYesNo(string question)
    {
        while (true)
        {
            Console.Write(question + " (Y/N): ");
            string input = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (input == "Y" || input == "YES")
                return true;
            if (input == "N" || input == "NO")
                return false;
            ConsoleUI.ShowError("Please type Y or N.");
        }
    }

    public static string ReadChoiceFromList(string title, string[] items)
    {
        Console.WriteLine(title);
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine("  " + (i + 1) + ". " + items[i]);
        int choice = ReadIntInRange("Choose (1-" + items.Length + "): ", 1, items.Length);
        return items[choice - 1];
    }
}
