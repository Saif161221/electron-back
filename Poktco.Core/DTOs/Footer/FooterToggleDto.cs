using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Footer
{
    public class FooterToggleDto
    {
        //public int Id { get; set; }
        public bool? IsAboutStoreEnabled { get; set; }
        public bool? IsTaxNumberEnabled { get; set; }
        public bool? IsFacebookEnabled { get; set; }
        public bool? IsTwitterEnabled { get; set; }
        public bool? IsInstagramEnabled { get; set; }
        public bool? IsSnapchatEnabled { get; set; }
        public bool? IsTikTokEnabled { get; set; }
        public bool? IsYouTubeEnabled { get; set; }
        public bool? IsLocationEnabled { get; set; }
        public bool? IsAddressEnabled { get; set; }
        public bool? IsPhoneEnabled { get; set; }
        public bool? IsEmailEnabled { get; set; }
    }
}
