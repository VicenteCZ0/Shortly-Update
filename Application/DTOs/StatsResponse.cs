using System.Xml.Serialization;

namespace Shortly.Application.DTOs;

/// <summary>
/// Aggregated usage statistics for GET /api/stats.
/// </summary>
[XmlRoot("StatsResponse")]
public class StatsResponse
{
    public int TotalUrls { get; init; }
    public int TotalClicks { get; init; }
    public LinkResponse? MostClicked { get; init; }
}
