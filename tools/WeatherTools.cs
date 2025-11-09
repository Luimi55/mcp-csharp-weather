using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace mcp_csharp_weather.tools
{
    [McpServerToolType]
    public sealed class WeatherTools
    {
        [McpServerTool, Description("Get weather forecast for a city.")]
        public static async Task<string> GetForecast(
        HttpClient client,
        [Description("City name")] string city)
        {
            var pointUrl = string.Create(CultureInfo.InvariantCulture, $"search?name={city}&count=1&language=en&format=json");
            using var locationDocument = await client.ReadJsonDocumentAsync(pointUrl);
            var root = locationDocument.RootElement;
            var results = root.GetProperty("results").EnumerateArray().ToList();
            if( results.Count() == 0 )
            {
                return "Location not found.";
            }
            var firstResult = results[0];
            double lat = firstResult.GetProperty("latitude").GetDouble();
            double lon = firstResult.GetProperty("longitude").GetDouble();

            using var forecastDocument = await client.ReadJsonDocumentAsync($"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&hourly=temperature_2m&current=temperature_2m,precipitation,rain,is_day");

            return forecastDocument.RootElement.GetRawText();
        }
    }
}