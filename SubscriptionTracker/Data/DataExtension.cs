using Microsoft.EntityFrameworkCore;
using SubscriptionTracker.Models;

namespace SubscriptionTracker.Data;

public static class MigrationDB
{
    public static async Task MigrateAsyncDB(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SubscriptionDBContext>();
        await dbContext.Database.MigrateAsync();        
    }

    public static void AddSubscriptionDB(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(name: "SubscriptionDB");

        builder.Services.AddSqlite<SubscriptionDBContext>(connectionString: connectionString);
    }
}