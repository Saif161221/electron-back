using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.FixedPage
{
    public class CreateFixedPageDto
    {
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
    }

}
