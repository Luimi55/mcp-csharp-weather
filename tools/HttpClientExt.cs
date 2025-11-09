using System.Text.Json;

namespace mcp_csharp_weather.tools
{
    public static class HttpClientExt
    {
    public static async Task<JsonDocument> ReadJsonDocumentAsync(this HttpClient client, string requestUri)
    {
        using var response = await client.GetAsync(requestUri);
        if (!response.IsSuccessStatusCode)
        {
            return JsonDocument.Parse("{}");
        }
        return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
    }
    }
}