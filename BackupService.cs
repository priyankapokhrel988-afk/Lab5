using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

/// <summary>
/// Copies results.json into the "backups" folder, and restores it from a backup.
/// </summary>
public class BackupService
{
    private string dataFile;
    private string backupFolder;

    public BackupService(string dataFile, string backupFolder)
    {
        this.dataFile = dataFile;
        this.backupFolder = backupFolder;
    }

    // ------------------------------------------------------------ Task 5
    /// <summary>
    /// Copies the data file into the backup folder with the date and time in its name.
    /// Returns the backup's path.
    /// </summary>
    public string CreateBackup()
    {
        return null;   // TODO (Task 5)
    }

    /// <summary>
    /// Replaces the data file with a backup, but only if the backup holds valid player JSON.
    /// Returns false (and changes nothing) if it does not.
    /// </summary>
    public bool Restore(string backupPath)
    {
        return false;   // TODO (Task 5)
    }

    // ------------------------------------------------------------ Given
    /// <summary>All backups, newest first.</summary>
    public List<string> ListBackups()
    {
        if (!Directory.Exists(backupFolder))
            return new List<string>();
        string[] files = Directory.GetFiles(backupFolder, "results_*.json");
        Array.Sort(files);
        Array.Reverse(files);
        return new List<string>(files);
    }
}
