using DominLayer.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Data.Contexts;
using Presistence.Repositories;
using Service;
using Service.MappingProfiles;
using ServiceAbstraction;
using Microsoft.EntityFrameworkCore;

namespace Api_Session_01
{
    public class Program
    {
        public static void Main(string[] args)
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

            var app = builder.Build();

            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
