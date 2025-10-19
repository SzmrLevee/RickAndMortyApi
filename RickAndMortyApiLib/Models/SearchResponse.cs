namespace RickAndMortyApiLib.Models
{
    public class SearchResponse<T>
    {
        public required Info Info { get; init; }
        public required List<T> Results { get; init; }
    }

    public class Info
    {
        public int Count { get; init; }
        public int Pages { get; init; }
        public string? Next { get; init; }
        public string? Prev { get; init; }
    }
}
