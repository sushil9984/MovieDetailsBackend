namespace MovieDetailsBackend.HealthChecks
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Diagnostics.HealthChecks;
    using MovieDetailsBackend.Data;

    /// <summary>
    /// Readiness check: can the app open a connection to PostgreSQL?
    /// </summary>
    public class DatabaseHealthCheck(MoviesDbContext dbContext) : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                return await dbContext.Database.CanConnectAsync(cancellationToken)
                    ? HealthCheckResult.Healthy("PostgreSQL reachable.")
                    : new HealthCheckResult(context.Registration.FailureStatus, "Cannot connect to PostgreSQL.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                return new HealthCheckResult(context.Registration.FailureStatus, "PostgreSQL check failed.", ex);
            }
        }
    }
}
