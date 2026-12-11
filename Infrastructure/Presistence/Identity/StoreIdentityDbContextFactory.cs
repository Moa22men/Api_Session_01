using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence.Identity
{
    public class StoreIdentityDbContextFactory : IDesignTimeDbContextFactory<StoreIdentityDbContext>
    {
        public StoreIdentityDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<StoreIdentityDbContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=ECommerceIdentityDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new StoreIdentityDbContext(optionsBuilder.Options);
        }
    }
}
