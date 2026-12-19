using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.HelpService
{
    public class CreateHelpServiceDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Link { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
