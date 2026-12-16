using System;
using System.IO;

/// <summary>
/// Singleton logger. Writes to log.txt only. Each line shows who was logged in (an audit trail).
/// </summary>
public class Logger
{
    private static Logger instance;
    private static string logFile = "log.txt";

    private Logger() { }

    public static Logger GetInstance()
    {
        if (instance == null)
            instance = new Logger();
        return instance;
    }

    /// <summary>The username shown in each log line. Set on log in and cleared on log out.</summary>
    public string CurrentUser { get; set; }

    public void Log(string message)
    {
        string who = CurrentUser ?? "-";
        string entry = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] [" + who + "] " + message;
        File.AppendAllText(logFile, entry + Environment.NewLine);
    }
}
