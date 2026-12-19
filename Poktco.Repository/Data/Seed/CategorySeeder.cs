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
    public static class CategorySeeder
    {
        public static async Task SeedAsync(StoreContext context)
        {
            if (await context.Categories.AnyAsync()) return;

            var categories = new List<Category>
            {
                new() { Name = "Shoes", Description = "Running and lifestyle shoes" },
                new() { Name = "Clothes", Description = "Sports and casual clothing" },
                new() { Name = "Accessories", Description = "Watches, caps, and more" },
                new() { Name = "Bags", Description = "Gym and travel bags" },
                new() { Name = "Socks", Description = "High performance socks" },
                new() { Name = "Jackets", Description = "Winter and training jackets" },
                new() { Name = "Shorts", Description = "Running and gym shorts" },
                new() { Name = "T-Shirts", Description = "Casual and sport t-shirts" },
                new() { Name = "Hoodies", Description = "Stylish hoodies for cold weather" },
                new() { Name = "Tracksuits", Description = "Full body sportswear" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }
    }
}
