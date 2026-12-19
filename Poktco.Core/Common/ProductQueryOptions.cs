using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Common
{
    public class ProductQueryOptions : QueryOptions
    {
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
    }

}
