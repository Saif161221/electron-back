using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Product
{
    // In admin panel 
    public class ProductAdminDetailsDto : ProductDetailsDto
    {
        public int RealSoldCount { get; set; }
    
    }
}
