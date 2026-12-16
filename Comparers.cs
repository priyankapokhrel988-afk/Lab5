using System;
using System.Collections.Generic;

/// <summary>Highest points first, then name A to Z.</summary>
public class PointsComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = b.Points.CompareTo(a.Points);
        if (result != 0)
            return result;
        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Platinum first, then Gold, Silver, Bronze; then points; then name.</summary>
public class TierComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = Array.IndexOf(Player.TierOrder, a.Tier).CompareTo(Array.IndexOf(Player.TierOrder, b.Tier));
        if (result != 0)
            return result;
        result = b.Points.CompareTo(a.Points);
        if (result != 0)
            return result;
        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Newest last match first (players with no match go last), then name.</summary>
public class DateComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        DateTime dateA = a.LastMatch ?? DateTime.MinValue;
        DateTime dateB = b.LastMatch ?? DateTime.MinValue;
        int result = dateB.CompareTo(dateA);
        if (result != 0)
            return result;
        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }
}
