using DominLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence
{

    public class DataSeeding
    {
        private readonly StoreDbContext _dbContext;

        public DataSeeding(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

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
        


            
        
    }
}
