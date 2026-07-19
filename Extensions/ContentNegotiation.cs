using System.Text;
using System.Xml.Serialization;
using System.Text.Json;

namespace Shortly.Extensions;

/// <summary>
/// Wrapper used to give a serializable XML root to collections.
/// XmlSerializer cannot serialize a bare List&lt;T&gt; with a stable root element name,
/// so we wrap it in &lt;ArrayOf... &gt; via this container.
/// </summary>
[XmlRoot("Items")]
public class XmlListWrapper<T>
{
    [XmlElement("Item")]
    public List<T> Items { get; set; } = new();
}

/// <summary>
/// Central content-negotiation helper.
/// Inspects the incoming Accept header and returns an IResult serialized as JSON or XML.
/// Returns 406 Not Acceptable when the client asks for a format we do not support.
/// </summary>
public static class ContentNegotiation
{
    private const string Json = "application/json";
    private const string Xml = "application/xml";
    private const string TextXml = "text/xml";

    /// <summary>
    /// Negotiates the response format for a single object.
    /// </summary>
    public static IResult Negotiate<T>(HttpContext http, T payload, int statusCode = StatusCodes.Status200OK)
    {
        var format = ResolveFormat(http);

        return format switch
        {
            Format.Json => JsonResult(payload, statusCode),
            Format.Xml => XmlResult(payload, statusCode),
            _ => Results.StatusCode(StatusCodes.Status406NotAcceptable)
        };
    }

    /// <summary>
    /// Negotiates the response format for a collection.
    /// In XML the list is wrapped in &lt;Items&gt;&lt;Item&gt;...&lt;/Item&gt;&lt;/Items&gt;.
    /// </summary>
    public static IResult NegotiateList<T>(HttpContext http, List<T> payload, int statusCode = StatusCodes.Status200OK)
    {
        var format = ResolveFormat(http);

        return format switch
        {
            Format.Json => JsonResult(payload, statusCode),
            Format.Xml => XmlResult(new XmlListWrapper<T> { Items = payload }, statusCode),
            _ => Results.StatusCode(StatusCodes.Status406NotAcceptable)
        };
    }

    private enum Format { Json, Xml, Unsupported }

    /// <summary>
    /// Reads the Accept header and decides the output format.
    /// Absent or */* -> JSON. application/json -> JSON. application/xml or text/xml -> XML.
    /// Anything else -> Unsupported (406).
    /// </summary>
    private static Format ResolveFormat(HttpContext http)
    {
        var accept = http.Request.Headers.Accept.ToString();

        // No Accept header at all -> default to JSON.
        if (string.IsNullOrWhiteSpace(accept))
            return Format.Json;

        // Split on commas to inspect each media type the client listed.
        var accepted = accept.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var raw in accepted)
        {
            // Strip quality values like ";q=0.9".
            var media = raw.Split(';', 2)[0].Trim().ToLowerInvariant();

            if (media is "*/*" or "application/*")
                return Format.Json;

            if (media == Json)
                return Format.Json;

            if (media is Xml or TextXml)
                return Format.Xml;
        }

        // Client sent an Accept header but none of the values are supported.
        return Format.Unsupported;
    }

    private static IResult JsonResult<T>(T payload, int statusCode)
    {
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });
        return Results.Content(json, Json, Encoding.UTF8, statusCode);
    }

    private static IResult XmlResult<T>(T payload, int statusCode)
    {
        var serializer = new XmlSerializer(typeof(T));
        using var stringWriter = new StringWriter();
        serializer.Serialize(stringWriter, payload);
        return Results.Content(stringWriter.ToString(), Xml, Encoding.UTF8, statusCode);
    }
}
