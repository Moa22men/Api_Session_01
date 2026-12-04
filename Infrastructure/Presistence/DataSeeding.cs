using Persistence.Data.Contexts;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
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
                var productBrandsData1 = File.ReadAllTextAsync(@"..\Infrastructure\Persistence...");
                var productBrands1 = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandsData1);
                if (productBrands1 is not null && productBrands1.Any())
                {
                    _dbContext.ProductBrands.AddRange(productBrands);
                }
            }

            if (!_dbContext.Products.Any())
            {
                var productsData = File.OpenRead(@"..\Infrastructure\Persistence\Data\Data...");
                var products = await JsonSerializer.DeserializeAsync<List<Product>>(productsData...);
                if (products is not null && products.Any())
                {
                    await _dbContext.Products.AddRangeAsync(products);
                }
            }
        }
        


            
        
    }
}
