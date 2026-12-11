namespace MovieDetailsBackend.HealthChecks
{
    using System;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Diagnostics.HealthChecks;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.DependencyInjection;

    public static class HealthCheckExtensions
    {
        public const string ReadinessPath = "/health";
        public const string LivenessPath = "/health/live";

        public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddCheck<DatabaseHealthCheck>("postgres", timeout: TimeSpan.FromSeconds(5));

            return services;
        }

        /// <summary>
        /// Same split as the DataManagement apps: readiness runs every check, liveness runs none,
        /// so a database outage takes the pod out of the Service instead of restarting it.
        /// </summary>
        public static IEndpointRouteBuilder MapAppHealthChecks(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapHealthChecks(ReadinessPath);
            endpoints.MapHealthChecks(LivenessPath, new HealthCheckOptions { Predicate = _ => false });

            return endpoints;
        }
    }
}
