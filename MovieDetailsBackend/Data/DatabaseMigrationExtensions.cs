namespace MovieDetailsBackend.Data
{
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    public static class DatabaseMigrationExtensions
    {
        /// <summary>
        /// Applies pending EF Core migrations when the "MigrateDatabase" setting is true.
        /// EF Core 9+ takes a database lock while migrating, so several pods starting at once is safe.
        /// </summary>
        public static async Task MigrateDatabaseAsync(this IHost host, CancellationToken cancellationToken = default)
        {
            var configuration = host.Services.GetRequiredService<IConfiguration>();
            if (!configuration.GetValue<bool>("MigrateDatabase"))
            {
                return;
            }

            using var scope = host.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<MoviesDbContext>>();
            var db = scope.ServiceProvider.GetRequiredService<MoviesDbContext>();

            logger.LogInformation("Applying database migrations for {DbContext}", nameof(MoviesDbContext));
            await db.Database.MigrateAsync(cancellationToken);
            logger.LogInformation("Database migrations complete for {DbContext}", nameof(MoviesDbContext));
        }
    }
}
