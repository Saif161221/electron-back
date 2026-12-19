using Microsoft.EntityFrameworkCore;
using Poktco.Core.Models.Entites;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Data.Seed
{
    public static class BrandSeeder
    {
        public static async Task SeedAsync(StoreContext context)
        {
            if (await context.Brands.AnyAsync()) return;

            var brands = new List<Brand>
            {
                new() { Name = "Nike" },
                new() { Name = "Adidas" },
                new() { Name = "Puma" },
                new() { Name = "Reebok" },
                new() { Name = "Under Armour" },
                new() { Name = "New Balance" },
                new() { Name = "ASICS" },
                new() { Name = "Converse" },
                new() { Name = "Vans" },
                new() { Name = "Fila" }
            };

            await context.Brands.AddRangeAsync(brands);
            await context.SaveChangesAsync();
        }
    }
}

