namespace MovieDetailsBackend
{
    using FluentValidation;
    using MediatR;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.EntityFrameworkCore;
    using MovieDetailsBackend.Data;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using MovieDetailsBackend.Constants;
    using MovieDetailsBackend.Extensions;
    using MovieDetailsBackend.HealthChecks;
    using MovieDetailsBackend.Services;
    using Npgsql;

    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddSwaggerDocument(configure => configure.Title = MovieDetailsConstants.SwaggerTitle);

            // Npgsql tries Kerberos (GSS) encryption first by default; the container has no Kerberos
            // library, which logs "Cannot load library libgssapi_krb5.so.2" on every start. We use
            // password + TLS, so turn the attempt off.
            var connectionString = new NpgsqlConnectionStringBuilder(
                Configuration.GetConnectionString(MovieDetailsConstants.MoviesDbConnectionStringName))
            {
                GssEncryptionMode = GssEncryptionMode.Disable,
            }.ConnectionString;

            services.AddDbContext<MoviesDbContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<IRepository, Repository>();

            services.AddAppHealthChecks();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Startup).Assembly));
            services.AddValidatorsFromAssembly(typeof(Startup).Assembly);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseOpenApi();
            app.UseSwaggerUi();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors(options => options.AllowAnyOrigin().AllowAnyHeader());

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapAppHealthChecks();
            });
        }
    }
}
