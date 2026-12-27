using System.Text.Json.Serialization;

namespace Refresher.Core.Verification.AutoDiscover;

public class AutoDiscoverDigestKeys
{
    [JsonPropertyName("sha1")]
    public string Sha1 { get; set; } = "";

    [JsonPropertyName("hmac")]
    public string Hmac { get; set; } = ""; // TODO use for LBP3 PS4
}