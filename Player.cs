using System;
using System.Text.Json.Serialization;

/// <summary>
/// One Sky Runner Cup player and their results.
/// </summary>
public class Player : IComparable<Player>
{
    /// <summary>Tiers from highest to lowest.</summary>
    public static readonly string[] TierOrder = { "Platinum", "Gold", "Silver", "Bronze" };

    public string Tag { get; set; }
    public string Name { get; set; }
    public string Tier { get; set; }
    public int Points { get; set; }
    public int Wins { get; set; }
    public int Matches { get; set; }
    public double HoursPlayed { get; set; }
    public DateTime? LastMatch { get; set; }   // null until the first match

    /// <summary>Leaderboard position, worked out from Points. Not saved.</summary>
    [JsonIgnore]
    public int Rank { get; set; }

    public Player() { }

    public Player(string tag, string name, string tier)
    {
        Tag = tag;
        Name = name;
        Tier = tier;
    }

    /// <summary>Default order: by name, A to Z, ignoring capitals.</summary>
    public int CompareTo(Player other)
    {
        return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }
}
