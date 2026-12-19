using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Footer
{
    public class CreateFooterDto
    {
        // Basic Info
        public string? AboutStore { get; set; }
        public string? TaxNumber { get; set; }

        // Social Links
        public string? FacebookLink { get; set; }
        public string? TwitterLink { get; set; }
        public string? InstagramLink { get; set; }
        public string? SnapchatLink { get; set; }
        public string? TikTokLink { get; set; }
        public string? YouTubeLink { get; set; }
        public string? LocationLink { get; set; }

        // Contact Info
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }

}
