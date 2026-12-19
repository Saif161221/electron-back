using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class FixedPage : BaseEntity
    {
        public string Title { get; set; } 
        public string? Content { get; set; } 
    }

}
