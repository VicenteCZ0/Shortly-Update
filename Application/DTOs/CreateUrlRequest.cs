using System.Xml.Serialization;

namespace Shortly.Application.DTOs;

/// <summary>
/// Request body for POST /api/urls. Carries the original URL to be shortened.
/// The [XmlRoot] attribute lets the XML deserializer accept a &lt;CreateUrlRequest&gt; root element.
/// </summary>
[XmlRoot("CreateUrlRequest")]
public class CreateUrlRequest
{
    public string Url { get; set; } = null!;
}
