/// <summary>
/// Creates the services and starts the app.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        AuthService auth = new AuthService(new JsonRepository<User>("users.json"));
        PlayerManager players = new PlayerManager(new JsonRepository<Player>("results.json"));
        ReportService reports = new ReportService();
        BackupService backups = new BackupService("results.json", "backups");

        App app = new App(auth, players, reports, backups);
        app.Run();
    }
}
