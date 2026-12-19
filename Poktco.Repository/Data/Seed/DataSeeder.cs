using Microsoft.Extensions.Logging;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Data.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAllAsync(StoreContext context, ILogger logger)
        {
            try
            {
                await BrandSeeder.SeedAsync(context);
                await CategorySeeder.SeedAsync(context);
                await ProductSeeder.SeedAsync(context);
                await FixedPageSeeder.SeedAsync(context);

                await context.SaveChangesAsync();
                logger.LogInformation(" All seed data inserted successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, " Error during seeding data");
            }
        }
    }
}
