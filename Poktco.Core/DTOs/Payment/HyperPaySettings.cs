using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Payment
{
    public class HyperPaySettings
    {
        public string AccessToken { get; set; }
        public string ApiBaseUrl { get; set; }
        public string Secret { get; set; }
        public Dictionary<string, string> Entities { get; set; }
        public bool TestMode { get; set; }
    }
}
