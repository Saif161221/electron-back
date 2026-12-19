using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class Footer : BaseEntity
    {
        // Basic Info
        public string? AboutStore { get; set; }
        public bool IsAboutStoreEnabled { get; set; } = true;

        public string? TaxNumber { get; set; }
        public bool IsTaxNumberEnabled { get; set; } = true;

        // Social Links
        public string? FacebookLink { get; set; }
        public bool IsFacebookEnabled { get; set; } = true;

        public string? TwitterLink { get; set; }
        public bool IsTwitterEnabled { get; set; } = true;

        public string? InstagramLink { get; set; }
        public bool IsInstagramEnabled { get; set; } = true;

        public string? SnapchatLink { get; set; }
        public bool IsSnapchatEnabled { get; set; } = true;

        public string? TikTokLink { get; set; }
        public bool IsTikTokEnabled { get; set; } = true;

        public string? YouTubeLink { get; set; }
        public bool IsYouTubeEnabled { get; set; } = true;

        public string? LocationLink { get; set; }
        public bool IsLocationEnabled { get; set; } = true;

        // Contact Info
        public string? Address { get; set; }
        public bool IsAddressEnabled { get; set; } = true;

        public string? PhoneNumber { get; set; }
        public bool IsPhoneEnabled { get; set; } = true;

        public string? Email { get; set; }
        public bool IsEmailEnabled { get; set; } = true;
    }
}
