using Microsoft.EntityFrameworkCore;
using MovieApi.Middleware;
using MovieContracts;
using MovieCore.DomainContracts;
using MovieData;
using MovieData.Extensions;
using MovieData.Repositories;
using MovieServices;

namespace MovieApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieContext") ?? throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            builder.Services.AddDbContext<MovieContext>(options =>
                options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly("MovieData")));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            // Controllers ligger i MoviePresentation. Newtonsoft behövs för JSON Patch.
            builder.Services.AddControllers()
                .AddNewtonsoftJson()
                .AddApplicationPart(typeof(MoviePresentation.AssemblyReference).Assembly);

            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Fyll databasen med testdata om den är tom
            app.Services.SeedData();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}