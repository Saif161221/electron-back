using Microsoft.EntityFrameworkCore;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Data.Seed
{
    public static class ProductSeeder
    {
        public static async Task SeedAsync(StoreContext context)
        {
            if (await context.Products.AnyAsync()) return;

            var brand = await context.Brands.FirstOrDefaultAsync(b => b.Name == "Nike");
            var category = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Shoes");

            if (brand == null || category == null) return;

            var products = new List<Product>();

            for (int i = 1; i <= 10; i++)
            {
                var product = new Product
                {
                    Name = $"Nike Air Max {i}",
                    Slug = $"nike-air-max-{i}-{Guid.NewGuid().ToString().Substring(0, 5)}",
                    Description = $"High-performance running shoes version {i}. Stylish and comfortable.",
                    Price = 90 + i * 5,
                    StockQuantity = 100 + i * 10,
                    RealSoldCount = 10 * i,
                    FakeSoldCount = 5 * i,
                    SKU = $"SKU-NIKE-{i:000}",
                    CategoryId = category.Id,
                    BrandId = brand.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-i),

                    Images = new List<Image>
                    {
                        new Image { ImageLink = $"/Images/Products/nike-air-max-{i}.jpg", IsActive = true }
                    },

                    Discount = i % 2 == 0
                        ? new Discount
                        {
                            DiscountType = DiscountType.Percentage,
                            Value = 10,
                            StartDate = DateTime.UtcNow.AddDays(-10),
                            EndDate = DateTime.UtcNow.AddDays(10),
                            IsActive = true
                        }
                        : null,

                    MainRating = 4.5m,
                    ReviewCount = 20 + i
                };

                products.Add(product);
            }

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}
