using System.Text.Json.Serialization;

namespace PeriodicIpCheck;

internal class IpRecord
{
    [JsonPropertyName("ip")]
    public string IP { get; set; } = string.Empty;
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;
    [JsonPropertyName("cc")]
    public string CountryCode { get; set; } = string.Empty;
    [JsonPropertyName("TimeStamp")]
    public DateTime? TimeStamp { get; set; } = DateTime.UtcNow;

    public override string ToString() => ToString(true);

    public string ToString(bool inline = true)
    {
        var localTimeStamp = TimeStamp?.ToLocalTime();

        if (inline)
            return $"Time: {localTimeStamp} IP: {IP} Country: {Country} Country code: {CountryCode}";
        else
            return $"IpRecord:\n\tTime: {localTimeStamp}\n\tIP: {IP}\n\tCountry: {Country}\n\tCountry code: {CountryCode}";
    }
}
