using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Common
{
    public class PaginationParameters
    {
        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 10000)]
        public int PageSize { get; set; } = 10;


        //[System.Text.Json.Serialization.JsonIgnore]        
        //[Newtonsoft.Json.JsonIgnore]                       
        //public int Skip => (PageNumber - 1) * PageSize;
    }

}
