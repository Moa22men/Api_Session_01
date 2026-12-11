using DominLayer.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using Persistence.Data.Contexts;
using Presistence;
using Presistence.Repositories;
using Service;
using Service.MappingProfiles;
using ServiceAbstraction;

namespace Api_Session_01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Add Controllers & point to Presention assembly
            builder.Services.AddControllers()
                .AddApplicationPart(typeof(Presention.AssemblyReference).Assembly);

            // 2. Register UnitOfWork and ServiceManager
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            // 3. Register AutoMapper (use either line below, not both)
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(ProductProfile).Assembly);
            });

            builder.Services.AddTransient<PictureUrlResolver>();

            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();

            

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
                await dataSeeding.IdentityDataSeedAsync();
            }

            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }

        
    }
}
