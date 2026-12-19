using Newtonsoft.Json;

public class HyperPayPaymentStatusResponse
{
    [JsonProperty("result")]
    public ResultData Result { get; set; }

    [JsonProperty("buildNumber")]
    public string BuildNumber { get; set; }

    [JsonProperty("timestamp")]
    public string Timestamp { get; set; }

    [JsonProperty("ndc")]
    public string Ndc { get; set; }
}

public class ResultData
{
    [JsonProperty("code")]
    public string Code { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }
}
