using System;
using System.Collections.Generic;

/// <summary>
/// Business logic for players (from Labs 2 to 4): register, record results, withdraw,
/// sort, rank and search. Every change is saved straight away.
/// </summary>
public class PlayerManager
{
    public static readonly string[] SortOrders =
        { "Name (A-Z)", "Leaderboard (points)", "Tier", "Last match", "Most active (hours)" };

    private List<Player> players;
    private JsonRepository<Player> repository;

    public PlayerManager(JsonRepository<Player> repository)
    {
        this.repository = repository;
        Reload();
    }

    /// <summary>Loads the players again (used after a restore).</summary>
    public void Reload()
    {
        players = repository.Load();
        if (players.Count == 0)
        {
            Logger.GetInstance().Log("No players found. Adding 12 starter players.");
            players = StarterData.CreatePlayers();
            repository.Save(players);
        }
        AssignRanks();
    }

    public int Count
    {
        get { return players.Count; }
    }

    // ------------------------------------------------------------ Sorting and ranks
    public List<Player> GetSorted(string order)
    {
        List<Player> copy = new List<Player>(players);
        if (order == "Leaderboard (points)")
            copy.Sort(new PointsComparer());
        else if (order == "Tier")
            copy.Sort(new TierComparer());
        else if (order == "Last match")
            copy.Sort(new DateComparer());
        else if (order == "Most active (hours)")
            BubbleSortByHours(copy);
        else
            copy.Sort();
        return copy;
    }

    /// <summary>
    /// Hand-written bubble sort (Labs 1 and 2): most hours played first.
    /// </summary>
    private void BubbleSortByHours(List<Player> list)
    {
        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - i - 1; j++)
            {
                if (list[j].HoursPlayed < list[j + 1].HoursPlayed)
                {
                    Player temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
    }

    private void AssignRanks()
    {
        List<Player> ordered = GetSorted("Leaderboard (points)");
        for (int i = 0; i < ordered.Count; i++)
        {
            if (i > 0 && ordered[i].Points == ordered[i - 1].Points)
                ordered[i].Rank = ordered[i - 1].Rank;
            else
                ordered[i].Rank = i + 1;
        }
    }

    // ------------------------------------------------------------ Searching
    public Player FindByTag(string tag)
    {
        foreach (Player p in players)
        {
            if (p.Tag.Equals(tag, StringComparison.OrdinalIgnoreCase))
                return p;
        }
        return null;
    }

    /// <summary>Linear search by full name in file order, counting the checks (Lab 4).</summary>
    public Player LinearSearchByName(string name, out int checks)
    {
        checks = 0;
        foreach (Player p in players)
        {
            checks++;
            if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                return p;
        }
        return null;
    }

    /// <summary>Binary search by full name on a list sorted by name, counting the checks (Lab 4).</summary>
    public Player BinarySearchByName(string name, out int checks)
    {
        List<Player> sorted = GetSorted("Name (A-Z)");
        checks = 0;
        int left = 0;
        int right = sorted.Count - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            checks++;
            int result = string.Compare(sorted[mid].Name, name, StringComparison.OrdinalIgnoreCase);
            if (result == 0)
                return sorted[mid];
            if (result < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return null;
    }

    public List<Player> SearchByPartialName(string text)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                result.Add(p);
        }
        result.Sort();
        return result;
    }

    public List<Player> FilterByTier(string tier)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.Tier == tier)
                result.Add(p);
        }
        result.Sort(new PointsComparer());
        return result;
    }

    public List<Player> FilterByPoints(int min, int max)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.Points >= min && p.Points <= max)
                result.Add(p);
        }
        result.Sort(new PointsComparer());
        return result;
    }

    public List<Player> FilterByDateRange(DateTime from, DateTime to)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.LastMatch.HasValue && p.LastMatch.Value.Date >= from.Date && p.LastMatch.Value.Date <= to.Date)
                result.Add(p);
        }
        result.Sort(new DateComparer());
        return result;
    }

    // ------------------------------------------------------------ Changes
    public void RegisterPlayer(string tag, string name, string tier)
    {
        if (FindByTag(tag) != null)
            throw new DuplicatePlayerException(tag);
        players.Add(new Player(tag, name, tier));
        Save();
        Logger.GetInstance().Log("Registered player " + tag + " (" + tier + ").");
    }

    public void RecordResult(Player player, int pointsEarned, bool won, double hours, DateTime matchDate)
    {
        if (pointsEarned < 0 || pointsEarned > 100)
            throw new ArgumentException("Points for one match must be from 0 to 100.");
        if (hours <= 0 || hours > 5)
            throw new ArgumentException("Hours for one match must be more than 0 and at most 5.");
        player.Points += pointsEarned;
        player.Matches++;
        player.HoursPlayed += hours;
        if (won)
            player.Wins++;
        if (!player.LastMatch.HasValue || matchDate > player.LastMatch.Value)
            player.LastMatch = matchDate;
        Save();
        Logger.GetInstance().Log("Recorded match for " + player.Tag + ": +" + pointsEarned + " points, " +
                                 (won ? "win" : "loss") + ".");
    }

    /// <summary>Changes a player's name and tier (Lab 3's "change tier").</summary>
    public void UpdatePlayer(Player player, string name, string tier)
    {
        if (Array.IndexOf(Player.TierOrder, tier) == -1)
            throw new ArgumentException("Unknown tier: " + tier);
        string oldTier = player.Tier;
        player.Name = name;
        player.Tier = tier;
        Save();
        Logger.GetInstance().Log("Updated player " + player.Tag + " (tier " + oldTier + " -> " + tier + ").");
    }

    public bool Withdraw(string tag)
    {
        Player player = FindByTag(tag);
        if (player == null)
            return false;
        players.Remove(player);
        Save();
        Logger.GetInstance().Log("Withdrew player " + player.Tag + ".");
        return true;
    }

    private void Save()
    {
        repository.Save(players);
        AssignRanks();
    }
}
