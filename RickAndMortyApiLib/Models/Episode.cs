using System.Text.Json.Serialization;

namespace RickAndMortyApiLib.Models
{
    public class Episode
    {
        public int Id { get; init; }
        public required string Name { get; init; }

        [JsonPropertyName("air_date")]
        public required string AirDate { get; init; }

        [JsonPropertyName("episode")]
        public required string Code { get; init; }

        public required string Url { get; init; }
    }
}
