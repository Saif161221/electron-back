using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Footer
{
    public class FooterDto
    {
        public int Id { get; set; }
        // Basic Info
        public string? AboutStore { get; set; }
        public bool IsAboutStoreEnabled { get; set; }

        public string? TaxNumber { get; set; }
        public bool IsTaxNumberEnabled { get; set; }

        // Social Links
        public string? FacebookLink { get; set; }
        public bool IsFacebookEnabled { get; set; }

        public string? TwitterLink { get; set; }
        public bool IsTwitterEnabled { get; set; }

        public string? InstagramLink { get; set; }
        public bool IsInstagramEnabled { get; set; }

        public string? SnapchatLink { get; set; }
        public bool IsSnapchatEnabled { get; set; }

        public string? TikTokLink { get; set; }
        public bool IsTikTokEnabled { get; set; }

        public string? YouTubeLink { get; set; }
        public bool IsYouTubeEnabled { get; set; }

        public string? LocationLink { get; set; }
        public bool IsLocationEnabled { get; set; }

        // Contact Info
        public string? Address { get; set; }
        public bool IsAddressEnabled { get; set; }

        public string? PhoneNumber { get; set; }
        public bool IsPhoneEnabled { get; set; }

        public string? Email { get; set; }
        public bool IsEmailEnabled { get; set; }
    }
}
