using System;
using System.Collections.Generic;

/// <summary>
/// How every screen looks: header, menus, coloured messages, tables and pauses.
/// </summary>
public static class ConsoleUI
{
    public const int Width = 81;

    /// <summary>Shown on the right of the header while someone is logged in.</summary>
    public static string StatusText { get; set; }

    public static void ShowHeader(string breadcrumb)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('=', Width));
        Console.WriteLine("  SKY RUNNER CUP MANAGER  |  Phewa Games  |  v1.0");
        Console.WriteLine(new string('=', Width));
        Console.ResetColor();
        string left = "  " + breadcrumb;
        string right = StatusText == null ? "" : "User: " + StatusText + "  ";
        if (left.Length + right.Length < Width)
            Console.WriteLine(left.PadRight(Width - right.Length) + right);
        else
            Console.WriteLine(left + " | " + right);
        Console.WriteLine(new string('-', Width));
    }

    public static void ShowMenu(string[] options)
    {
        foreach (string option in options)
            Console.WriteLine("  " + option);
        Console.WriteLine();
    }

    public static void ShowError(string message)
    {
        WriteInColour("[ERROR] " + message, ConsoleColor.Red);
    }

    public static void ShowSuccess(string message)
    {
        WriteInColour("[OK] " + message, ConsoleColor.Green);
    }

    public static void ShowWarning(string message)
    {
        WriteInColour("[!] " + message, ConsoleColor.Yellow);
    }

    private static void WriteInColour(string message, ConsoleColor colour)
    {
        Console.ForegroundColor = colour;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }

    public static void ShowPlayerTable(string title, List<Player> players, int totalPlayers)
    {
        if (players.Count == 0)
        {
            ShowWarning("No players match.");
            return;
        }
        Console.WriteLine(title);
        Console.WriteLine($"{"Rank",-6}{"Tag",-14}{"Name",-20}{"Tier",-10}{"Points",6}{"Wins",6}{"Hours",7}  " +
                          $"{"Last match",-10}");
        Console.WriteLine(new string('-', Width));
        foreach (Player p in players)
        {
            string last = p.LastMatch.HasValue ? p.LastMatch.Value.ToString("yyyy-MM-dd") : "-";
            Console.WriteLine($"{p.Rank,-6}{p.Tag,-14}{p.Name,-20}{p.Tier,-10}{p.Points,6}{p.Wins,6}" +
                              $"{p.HoursPlayed,7:F1}  {last}");
        }
        Console.WriteLine(new string('-', Width));
        Console.WriteLine("Showing " + players.Count + " of " + totalPlayers + " players");
    }
}
