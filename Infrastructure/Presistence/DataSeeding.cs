using DominLayer.Contracts;
using DominLayer.Models;
using DominLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Contexts;
using Persistence.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence
{

    public class DataSeeding(
        StoreDbContext _dbContext,
        StoreIdentityDbContext _identityDbContext,
        UserManager<ApplicationUser> _userManager,
        RoleManager<IdentityRole> _roleManager) : IDataSeeding
    {
        private readonly StoreDbContext _dbContext;

        public async Task DataSeedAsync()
        {
            try
            {
                if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                if (!_dbContext.ProductBrands.Any())
                {
                    // Add ProductBrands data here
                }

                if (!_dbContext.ProductTypes.Any())
                {
                    // Add ProductTypes data here
                }

                if (!_dbContext.Products.Any())
                {
                    // Add Products data here
                }

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                // TO DO
            }

            var productBrandsData = File.ReadAllText(
                    "Data/Seeding/productBrands.json");

            var productBrands =
                JsonSerializer.Deserialize<List<ProudctBrand>>(
                    productBrandsData);

            if (!_dbContext.ProductBrands.Any())
            {
                var brandsJson = await File.ReadAllTextAsync(@"..\Infrastructure\Presistence\Data\DataSeeding\brands.json");
                var ProudctBrand = JsonSerializer.Deserialize<List<ProudctBrand>>(brandsJson);

                if (productBrands is not null && productBrands.Count > 0)
                {
                    await _dbContext.ProductBrands.AddRangeAsync(productBrands);
                }
            }

            if (!_dbContext.Products.Any())
            {
                await using var productsStream = File.OpenRead(@"..\Infrastructure\Presistence\Data\DataSeeding\products.json");
                var products = await JsonSerializer.DeserializeAsync<List<Product>>(productsStream);

                if (products is not null && products.Count > 0)
                {
                    await _dbContext.Products.AddRangeAsync(products);
                }
            }
        }

        public async Task IdentityDataSeedAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser
                    {
                        Email = "Mohamed@gmail.com",
                        DisplayName = "Mohamed Ahmed",
                        PhoneNumber = "01234567890",
                        UserName = "MohamedAhmed"
                    };

                    var user02 = new ApplicationUser
                    {
                        Email = "Salma@gmail.com",
                        DisplayName = "Salma Mohamed",
                        PhoneNumber = "01234567891",
                        UserName = "SalmaMohamed"
                    };

                    await _userManager.CreateAsync(user01, "P@ssw0rd");
                    await _userManager.CreateAsync(user02, "P@ssw0rd");

                    await _userManager.AddToRoleAsync(user01, "Admin");
                    await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                }

                await _identityDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                // Log exception if needed
            }





        }
    }
}