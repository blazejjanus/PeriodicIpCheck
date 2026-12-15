using System.Text.Json;

namespace PeriodicIpCheck.Tests;

public class IpRecordTests
{
    [Test]
    public async Task Constructor_InitializesTimestampAsUtc()
    {
        var record = new IpRecord();

        await Assert.That(record.TimeStamp!.Value.Kind).IsEqualTo(DateTimeKind.Utc);
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ToString_FormatsTimestampInLocalTime(bool inline)
    {
        var timestamp = new DateTime(2025, 6, 1, 12, 30, 0, DateTimeKind.Utc);
        var record = new IpRecord
        {
            TimeStamp = timestamp,
            IP = "192.0.2.1",
            Country = "Example",
            CountryCode = "EX"
        };
        var expectedTime = timestamp.ToLocalTime().ToString();
        var expected = inline
            ? $"Time: {expectedTime} IP: 192.0.2.1 Country: Example Country code: EX"
            : $"IpRecord:\n\tTime: {expectedTime}\n\tIP: 192.0.2.1\n\tCountry: Example\n\tCountry code: EX";

        await Assert.That(record.ToString(inline)).IsEqualTo(expected);
    }

    [Test]
    public async Task Serialization_PreservesExistingTimestampPropertyAndUtcKind()
    {
        var timestamp = new DateTime(2025, 6, 1, 12, 30, 0, DateTimeKind.Utc);
        var record = new IpRecord { TimeStamp = timestamp };

        var json = JsonSerializer.Serialize(record);
        using var document = JsonDocument.Parse(json);
        var storedTimestamp = document.RootElement.GetProperty("TimeStamp").GetDateTime();
        var restoredRecord = JsonSerializer.Deserialize<IpRecord>(json);

        await Assert.That(storedTimestamp.Kind).IsEqualTo(DateTimeKind.Utc);
        await Assert.That(restoredRecord?.TimeStamp).IsEqualTo(timestamp);
    }
}
