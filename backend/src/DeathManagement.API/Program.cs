namespace DeathManagement.API;

internal static class Program
{
    static void Main(string[] args)
    {
        AppRuntime.InitializeSecurityAndAudit();
        var filteredArgs = args.Where(x => x != "--body-api").ToArray();
        BodyApiHost.Run(filteredArgs);
    }
}
