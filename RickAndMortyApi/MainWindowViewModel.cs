using RickAndMortyApiLib;
using RickAndMortyApiLib.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace RickAndMortyApi
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly ApiClient _api = new();

        private int totalCount;
        private Character? character;
        private IEnumerable<Episode>? episodes;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Query { get; set; } = string.Empty;

        public int TotalCount
        {
            get => totalCount;
            set { totalCount = value; Changed(); Changed(nameof(SummaryVisibility)); }
        }

        public Character? Character
        {
            get => character;
            set { character = value; Changed(); Changed(nameof(CharacterVisibility)); }
        }

        public IEnumerable<Episode>? Episodes
        {
            get => episodes;
            set { episodes = value; Changed(); Changed(nameof(EpisodesVisibility)); }
        }

        public Visibility SummaryVisibility => TotalCount > 0 ? Visibility.Visible : Visibility.Hidden;
        public Visibility CharacterVisibility => Character is not null ? Visibility.Visible : Visibility.Hidden;
        public Visibility EpisodesVisibility => Episodes is not null ? Visibility.Visible : Visibility.Hidden;

        public async Task SearchAsync()
        {
            Character = null;
            Episodes = null;
            TotalCount = 0;

            try
            {
                var search = await _api.GetAsync<SearchResponse<Character>>($"/character/?name={Uri.EscapeDataString(Query)}");
                TotalCount = search.Info.Count;

                if (search.Results.Count == 0)
                {
                    MessageBox.Show("Nincs találat erre a névre.");
                    return;
                }

                var c = search.Results[0];
                Character = c;

                var tasks = c.Episode.Select(url =>
                {
                    var endpoint = url.Replace("https://rickandmortyapi.com/api", string.Empty);
                    return _api.GetAsync<Episode>(endpoint);
                });

                var eps = await Task.WhenAll(tasks);

                Episodes = eps.OrderBy(e => e.Code);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt: {ex.Message}");
            }
        }

        private void Changed([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
