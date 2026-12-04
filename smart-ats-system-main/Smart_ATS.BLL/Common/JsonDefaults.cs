using System.Text.Json;
using System.Text.Json.Serialization;

namespace Smart_ATS.BLL.Common
{
    /// <summary>One shared JSON setup for everything the BLL stores as JSON (CV snapshot, match report).</summary>
    internal static class JsonDefaults
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };

        public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);

        public static T? Deserialize<T>(string? json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<T>(json, Options);
            }
            catch (JsonException)
            {
                return null; // old/corrupted rows should not crash a page
            }
        }
    }
}
