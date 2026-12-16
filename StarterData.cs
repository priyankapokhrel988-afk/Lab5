using System;
using System.Collections.Generic;

/// <summary>Players used the first time the app runs.</summary>
public static class StarterData
{
    public static List<Player> CreatePlayers()
    {
        List<Player> list = new List<Player>();
        list.Add(Make("SkyFox_7", "Sita Gurung", "Gold", 1480, 11, 16, 22.5, new DateTime(2026, 12, 5)));
        list.Add(Make("PokharaPro", "Aarav Karki", "Platinum", 1720, 15, 18, 30.0, new DateTime(2026, 12, 7)));
        list.Add(Make("MayaRuns", "Maya Thapa", "Silver", 1150, 7, 12, 14.0, new DateTime(2026, 11, 28)));
        list.Add(Make("Kiran_K", "Kiran Khadka", "Bronze", 820, 4, 10, 9.5, new DateTime(2026, 11, 20)));
        list.Add(Make("RamThapa_01", "Ram Thapa", "Gold", 1480, 12, 16, 21.0, new DateTime(2026, 12, 3)));
        list.Add(Make("Anisha_B", "Anisha Bhandari", "Platinum", 1655, 14, 17, 26.5, new DateTime(2026, 12, 6)));
        list.Add(Make("Rohan_X", "Rohan Shrestha", "Silver", 1420, 8, 13, 18.0, new DateTime(2026, 12, 1)));
        list.Add(Make("PriyaP", "Priya Poudel", "Bronze", 760, 3, 9, 7.5, new DateTime(2026, 11, 15)));
        list.Add(Make("BikashGo", "Bikash Gautam", "Gold", 1395, 10, 15, 19.5, new DateTime(2026, 12, 7)));
        list.Add(Make("SitaR", "Sita Rai", "Silver", 1150, 6, 12, 15.0, new DateTime(2026, 12, 2)));
        list.Add(Make("Nabin_99", "Nabin Adhikari", "Bronze", 1160, 5, 11, 12.5, new DateTime(2026, 11, 25)));
        list.Add(Make("Asmita_L", "Asmita Lama", "Platinum", 1350, 13, 17, 28.0, new DateTime(2026, 11, 30)));
        return list;
    }

    private static Player Make(string tag, string name, string tier, int points, int wins, int matches,
                               double hours, DateTime lastMatch)
    {
        Player p = new Player(tag, name, tier);
        p.Points = points;
        p.Wins = wins;
        p.Matches = matches;
        p.HoursPlayed = hours;
        p.LastMatch = lastMatch;
        return p;
    }
}
