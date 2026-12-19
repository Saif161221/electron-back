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
    public static class FixedPageSeeder
    {
        public static async Task SeedAsync(StoreContext context)
        {
            if (await context.FixedPages.AnyAsync()) return;

            var pages = new List<FixedPage>
        {
            new() { Title = "Privacy Policy", Content = "This is the privacy policy." },
            new() { Title = "Return Policy", Content = "This is the return policy." },
            new() { Title = "About Us", Content = "This is about us." },
            new() { Title = "Contact Us", Content = "Here is how to contact us." },
            new() { Title = "Our Partners", Content = "Details about our partners." },
            new() { Title = "Delivery Policy", Content = "This is the delivery policy." }
        };

            await context.FixedPages.AddRangeAsync(pages);
            await context.SaveChangesAsync();
        }
    }
}
