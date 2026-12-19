using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Payment
{
    public class HyperPayCheckoutResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("result")]
        public HyperPayResult Result { get; set; }

        [JsonProperty("buildNumber")]
        public string BuildNumber { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("ndc")]
        public string Ndc { get; set; }
        [JsonProperty("integrity")]
        public string Integrity { get; set; }
    }
}
