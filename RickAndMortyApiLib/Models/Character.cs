using System.Text.Json.Serialization;

namespace RickAndMortyApiLib.Models
{
    public class Character
    {
        public int Id { get; init; }
        public required string Name { get; init; }
        public required string Status { get; init; }
        public required string Species { get; init; }
        public string? Type { get; init; }
        public required string Gender { get; init; }
        public required OriginRef Origin { get; init; }
        public required LocationRef Location { get; init; }
        public required string Image { get; init; }
        public required List<string> Episode { get; init; }

        [JsonIgnore]
        public string HeaderLine => $"{Name} • {Status} • {Species}";
    }
}
