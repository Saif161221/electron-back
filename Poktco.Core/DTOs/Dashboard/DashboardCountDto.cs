using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Dashboard
{
    public class DashboardCountDto
    {
        public int UsersCount { get; set; }
        public int ProductsCount { get; set; }
        public int CategoriesCount { get; set; }
        public int BrandsCount { get; set; }
        public int OrdersCount { get; set; }
        public int BannersCount { get; set; }
        public int CouponsCount { get; set; }
        public int DeliveryMethodsCount { get; set; }
        public int DiscountedProductsCount { get; set; }
    }
}
