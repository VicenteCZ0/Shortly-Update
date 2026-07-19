using System.Xml.Serialization;
using System.Text.Json;
using Shortly.Application.DTOs;
using Shortly.Application.Interfaces;
using Shortly.Extensions;

namespace Shortly.Endpoints;

/// <summary>
/// REST API for the Shortly URL shortener.
/// Exposes the link functionality over standard HTTP verbs with JSON/XML content negotiation.
/// Authentication is not required for this delivery, so a fixed seeded user (id = 1) owns created links.
/// </summary>
public static class UrlApiEndpoint
{
    // Seeded admin user id used as the owner of links created via the API.
    private const long DefaultUserId = 1;

    public static void MapUrlApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        // POST /api/urls -> create a shortened URL. 201 on success.
        api.MapPost("/urls", async (HttpContext http, ILinkService linkService) =>
        {
            CreateUrlRequest? request;
            try
            {
                request = await ReadRequestBody(http);
            }
            catch
            {
                return Results.BadRequest();
            }

            if (request is null || string.IsNullOrWhiteSpace(request.Url))
                return Results.BadRequest();

            var created = await linkService.CreateLink(request.Url, DefaultUserId);
            return ContentNegotiation.Negotiate(http, created, StatusCodes.Status201Created);
        });

        // GET /api/urls -> list all shortened URLs. 200.
        api.MapGet("/urls", async (HttpContext http, ILinkService linkService) =>
        {
            var links = await linkService.GetAllLinks();
            return ContentNegotiation.NegotiateList(http, links);
        });

        // GET /api/urls/{id} -> details of one URL. 200 or 404.
        api.MapGet("/urls/{id:long}", async (long id, HttpContext http, ILinkService linkService) =>
        {
            try
            {
                var link = await linkService.GetLinkById(id);
                return ContentNegotiation.Negotiate(http, link);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        // DELETE /api/urls/{id} -> delete one URL. 204 on success, 404 if missing.
        api.MapDelete("/urls/{id:long}", async (long id, ILinkService linkService) =>
        {
            try
            {
                await linkService.DeleteLink(id);
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        // GET /api/stats -> aggregated usage statistics. 200.
        api.MapGet("/stats", async (HttpContext http, ILinkService linkService) =>
        {
            var links = await linkService.GetAllLinks();

            var stats = new StatsResponse
            {
                TotalUrls = links.Count,
                TotalClicks = links.Sum(l => l.Clicks),
                MostClicked = links.OrderByDescending(l => l.Clicks).FirstOrDefault()
            };

            return ContentNegotiation.Negotiate(http, stats);
        });
    }

    /// <summary>
    /// Reads and deserializes the request body according to the Content-Type header.
    /// application/xml or text/xml -> XML; anything else -> JSON.
    /// </summary>
    private static async Task<CreateUrlRequest?> ReadRequestBody(HttpContext http)
    {
        var contentType = http.Request.ContentType?.ToLowerInvariant() ?? string.Empty;
        using var reader = new StreamReader(http.Request.Body);
        var body = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(body))
            return null;

        if (contentType.Contains("xml"))
        {
            var serializer = new XmlSerializer(typeof(CreateUrlRequest));
            using var stringReader = new StringReader(body);
            return (CreateUrlRequest?)serializer.Deserialize(stringReader);
        }

        return JsonSerializer.Deserialize<CreateUrlRequest>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}
