using System;
using System.Collections.Generic;

/// <summary>
/// The Players menu (from Labs 2 to 4). Complete.
/// </summary>
public class PlayerScreens
{
    private static readonly DateTime SeasonStart = new DateTime(2026, 11, 1);
    private static readonly string[] SearchTypes =
    {
        "Tag (exact)",
        "Full name (binary vs linear search)",
        "Part of a name",
        "Tier",
        "Points range",
        "Last match between two dates"
    };

    private PlayerManager manager;

    public PlayerScreens(PlayerManager manager)
    {
        this.manager = manager;
    }

    public void ShowPlayersMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Players");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. View players",
                "2. Search players",
                "3. Register a player",
                "4. Record a match result",
                "5. Edit a player (name and tier)",
                "6. Withdraw a player",
                "0. Back to Main Menu"
            });
            switch (InputValidator.ReadMenuChoice(6))
            {
                case 1: ViewPlayers(); break;
                case 2: SearchPlayers(); break;
                case 3: RegisterPlayer(); break;
                case 4: RecordResult(); break;
                case 5: EditPlayer(); break;
                case 6: WithdrawPlayer(); break;
                case 0: back = true; break;
            }
        }
    }

    private void ViewPlayers()
    {
        ConsoleUI.ShowHeader("Main Menu > Players > View");
        string order = InputValidator.ReadChoiceFromList("Sort by:", PlayerManager.SortOrders);
        Console.WriteLine();
        ConsoleUI.ShowPlayerTable("Players by " + order, manager.GetSorted(order), manager.Count);
        ConsoleUI.Pause();
    }

    private void SearchPlayers()
    {
        ConsoleUI.ShowHeader("Main Menu > Players > Search");
        string type = InputValidator.ReadChoiceFromList("Search by:", SearchTypes);
        List<Player> result;
        string title;
        if (type == "Tag (exact)")
        {
            string tag = InputValidator.ReadIdentifier("Tag: ", "Tag");
            Player found = manager.FindByTag(tag);
            result = new List<Player>();
            if (found != null)
                result.Add(found);
            title = "Tag " + tag;
        }
        else if (type == "Full name (binary vs linear search)")
        {
            FindByFullName();
            return;
        }
        else if (type == "Points range")
        {
            int min = InputValidator.ReadIntInRange("Minimum points (0-10000): ", 0, 10000);
            int max = InputValidator.ReadIntInRange("Maximum points (" + min + "-10000): ", min, 10000);
            result = manager.FilterByPoints(min, max);
            title = "Players with " + min + " to " + max + " points";
        }
        else if (type == "Part of a name")
        {
            string text = InputValidator.ReadRequiredText("Text to find in names: ", 30);
            result = manager.SearchByPartialName(text);
            title = "Names containing \"" + text + "\"";
        }
        else if (type == "Tier")
        {
            string tier = InputValidator.ReadChoiceFromList("Tier:", Player.TierOrder);
            result = manager.FilterByTier(tier);
            title = tier + " players";
        }
        else
        {
            DateTime from = InputValidator.ReadDateInRange("From date (yyyy-MM-dd): ", SeasonStart, DateTime.Today);
            DateTime to = InputValidator.ReadDateInRange("To date (yyyy-MM-dd): ", from, DateTime.Today);
            result = manager.FilterByDateRange(from, to);
            title = "Last match from " + from.ToString("yyyy-MM-dd") + " to " + to.ToString("yyyy-MM-dd");
        }
        Console.WriteLine();
        ConsoleUI.ShowPlayerTable(title, result, manager.Count);
        ConsoleUI.Pause();
    }

    /// <summary>Shows how many checks binary and linear search each need (Lab 4).</summary>
    private void FindByFullName()
    {
        string name = InputValidator.ReadRequiredText("Full name: ", 30);
        int binaryChecks;
        int linearChecks;
        Player found = manager.BinarySearchByName(name, out binaryChecks);
        manager.LinearSearchByName(name, out linearChecks);
        Console.WriteLine();
        if (found == null)
            ConsoleUI.ShowWarning("No player called " + name + ".");
        else
            ConsoleUI.ShowPlayerTable("Result", new List<Player> { found }, manager.Count);
        Console.WriteLine();
        Console.WriteLine("Binary search checks: " + binaryChecks + " (on " + manager.Count + " players sorted by name)");
        Console.WriteLine("Linear search checks: " + linearChecks);
        ConsoleUI.Pause();
    }

    private void RegisterPlayer()
    {
        ConsoleUI.ShowHeader("Main Menu > Players > Register");
        string tag = InputValidator.ReadIdentifier("Tag (3-15 letters, digits or _): ", "Tag");
        if (manager.FindByTag(tag) != null)
        {
            ConsoleUI.ShowError("The tag " + tag + " is already registered.");
            ConsoleUI.Pause();
            return;
        }
        string name = InputValidator.ReadName("Name (2-30 characters): ");
        string tier = InputValidator.ReadChoiceFromList("Tier:", Player.TierOrder);

        Console.WriteLine();
        Console.WriteLine("  Tag:  " + tag);
        Console.WriteLine("  Name: " + name);
        Console.WriteLine("  Tier: " + tier);
        if (InputValidator.ReadYesNo("Register this player?"))
        {
            try
            {
                manager.RegisterPlayer(tag, name, tier);
                ConsoleUI.ShowSuccess(tag + " is registered.");
            }
            catch (DuplicatePlayerException ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
        }
        else
        {
            ConsoleUI.ShowWarning("Registration cancelled.");
        }
        ConsoleUI.Pause();
    }

    private void RecordResult()
    {
        ConsoleUI.ShowHeader("Main Menu > Players > Record a match result");
        Player player = FindPlayer("Tag: ");
        if (player == null)
            return;
        int points = InputValidator.ReadIntInRange("Points earned (0-100): ", 0, 100);
        bool won = InputValidator.ReadYesNo("Did " + player.Tag + " win?");
        double hours = InputValidator.ReadDoubleInRange("Hours played (0.1-5): ", 0.1, 5);
        DateTime date = InputValidator.ReadDateInRange("Match date (yyyy-MM-dd): ", SeasonStart, DateTime.Today);
        if (InputValidator.ReadYesNo("Save this result?"))
        {
            manager.RecordResult(player, points, won, hours, date);
            ConsoleUI.ShowSuccess("Result saved. " + player.Tag + " now has " + player.Points +
                                  " points (rank " + player.Rank + ").");
        }
        else
        {
            ConsoleUI.ShowWarning("Nothing was saved.");
        }
        ConsoleUI.Pause();
    }

    /// <summary>Changes a player's name and tier, with a confirmation (Lab 3).</summary>
    private void EditPlayer()
    {
        ConsoleUI.ShowHeader("Main Menu > Players > Edit");
        Player player = FindPlayer("Tag to edit: ");
        if (player == null)
            return;
        Console.WriteLine();
        string name = InputValidator.ReadName("New name (2-30 characters): ");
        string tier = InputValidator.ReadChoiceFromList("New tier:", Player.TierOrder);
        Console.WriteLine();
        Console.WriteLine("  Name: " + player.Name + "  ->  " + name);
        Console.WriteLine("  Tier: " + player.Tier + "  ->  " + tier);
        if (InputValidator.ReadYesNo("Save these changes?"))
        {
            manager.UpdatePlayer(player, name, tier);
            ConsoleUI.ShowSuccess(player.Tag + " has been updated.");
        }
        else
        {
            ConsoleUI.ShowWarning("Nothing was changed.");
        }
        ConsoleUI.Pause();
    }

    private void WithdrawPlayer()
    {
        ConsoleUI.ShowHeader("Main Menu > Players > Withdraw");
        Player player = FindPlayer("Tag to withdraw: ");
        if (player == null)
            return;
        if (InputValidator.ReadYesNo("Withdraw " + player.Tag + "? This cannot be undone."))
        {
            manager.Withdraw(player.Tag);
            ConsoleUI.ShowSuccess(player.Tag + " has been withdrawn.");
        }
        else
        {
            ConsoleUI.ShowWarning("Withdrawal cancelled.");
        }
        ConsoleUI.Pause();
    }

    /// <summary>Asks for a tag and shows the player. Shows an error and returns null if not found.</summary>
    private Player FindPlayer(string prompt)
    {
        string tag = InputValidator.ReadIdentifier(prompt, "Tag");
        Player player = manager.FindByTag(tag);
        if (player == null)
        {
            ConsoleUI.ShowError("No player with the tag " + tag + ".");
            ConsoleUI.Pause();
            return null;
        }
        ConsoleUI.ShowPlayerTable("Player", new List<Player> { player }, manager.Count);
        return player;
    }
}
