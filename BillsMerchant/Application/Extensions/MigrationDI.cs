using DbUp;
using Serilog;

namespace BillsMerchant.Application.Extensions;

public static class MigrationDI
{
    public static IServiceCollection MigrateDb(this IServiceCollection services, IConfiguration configuration,
        bool allowWeekendSeed = false)
    {
        var connectionString = configuration["DefaultConnection"] ?? "";
        var upgrader = DeployChanges.To
            .MySqlDatabase(connectionString)
            .WithScriptsFromFileSystem("Api/Scripts")
            .LogToConsole()
            .Build();

        var result = upgrader.PerformUpgrade();
        if (!result.Successful)
        {
            Log.Error("[MigrationError]",result.Error!);
        }
        Log.Information("Database migration complete");
        
        return services;
    }
}