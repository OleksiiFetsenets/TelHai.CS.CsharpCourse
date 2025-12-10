using System.Windows;
using TelHai.CS.CsharpCourse._05_WpfLinq.Models;

namespace TelHai.CS.CsharpCourse._05_WpfLinq
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml.
    /// Handles all user interface events, executes LINQ queries for sorting and filtering, 
    /// manages the song list lifecycle (Load, Add, Delete), and updates the app statistics display.
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Song> _allSongs;

        private bool indicator_sort1 = true;
        private bool indicator_sort2 = true;
        private bool indicator_shortlist = true;

        public MainWindow()
        {
            InitializeComponent();
            _allSongs = new List<Song>();
        }


        private void Btn_load_Click(object sender, RoutedEventArgs e)
        {
            _allSongs = RandomSongService.Instance.GenerateSongs(50);
            songListBox.ItemsSource = _allSongs;
        }


        private void Update(List<Song> songs)
        {
            songListBox.ItemsSource = null;
            songListBox.ItemsSource = songs;

            if (List_check())
            {
                double total = _allSongs.Sum(s => s.Duration);
                double avg = _allSongs.Average(s => s.Duration);
                string longest = songs.OrderByDescending(s => s.Duration).First().Title;

                if (txtTotal != null) txtTotal.Text = $"{total:F2}";
                if (txtAvg != null) txtAvg.Text = $"{avg:F2}";
                if (txtLongest != null) txtLongest.Text = longest;


            }
            else {

                if (txtTotal != null) txtTotal.Text = "0";
                if (txtAvg != null) txtAvg.Text = "0";
                if (txtLongest != null) txtLongest.Text = "None";
            }


        }

        private bool List_check() {
            if (_allSongs != null && _allSongs.Count > 0) {
                return true;
            }else
                {
                MessageBox.Show("Nothing to Sort list is empty");
                return false; }
        }

        private void Btn_delete_Click(object sender, RoutedEventArgs e)
        {
            if (songListBox.SelectedItem is Song selectedSong)
            {
                _allSongs.Remove(selectedSong);
                Update(_allSongs);
            }
            else
            {
                MessageBox.Show("Please select a song to delete.");
            }
        }

        private void Btn_add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddName.Text) || string.IsNullOrWhiteSpace(txtAddArtist.Text)) {
                MessageBox.Show("Fields Song Name and Artist are empty");
                return;
            }
            if (double.TryParse(txtAddDuration.Text, out double duration))
            {
                if (duration >= 1 && duration <=10) {
                    Song song = new Song(txtAddName.Text, txtAddArtist.Text, duration);
                    _allSongs.Add(song);
                    Update(_allSongs);
                    txtAddArtist.Clear();
                    txtAddDuration.Clear();
                    txtAddName.Clear();
                
                } else {
                    MessageBox.Show("Duration must be between 1 and 10.");
                }
            }
            else {
                MessageBox.Show("Duration must be a valid number.");
            }
        }

        private void Duration_sort_Click(object sender, RoutedEventArgs e)
        {
            if (List_check() == false) {
                return;
            }
            List<Song> sorted;
            if (indicator_sort1)
            {
                indicator_sort1 = false;
                sorted = _allSongs.OrderBy(s => s.Duration).ToList();
            }
            else {
                indicator_sort1 = true;
                sorted = _allSongs.OrderByDescending(s => s.Duration).ToList();
            }
            Update(sorted);
        }

        private void Title_sort_Click(object sender, RoutedEventArgs e)
        {

            if (List_check() == false)
            {
                return;
            }

            List<Song> sorted;
            if (indicator_sort2)
            {
                indicator_sort2 = false;
                sorted = _allSongs.OrderBy(s => s.Title).ToList();
            }
            else
            {
                indicator_sort2 = true;
                sorted = _allSongs.OrderByDescending(s => s.Title).ToList();
            }
            Update(sorted);
        }

        private void Btn_search_Click(object sender, RoutedEventArgs e)
        {
            if (List_check() == false)
            {
                return;
            }
            string sub_string = txtSearch.Text.ToLower();
            if (string.IsNullOrEmpty(sub_string)) {
                var sortedByTitle = _allSongs.OrderBy(s => s.Title).ToList();
                Update(sortedByTitle);
                return;
            }

            List<Song> result = (from s in _allSongs where
                                 s.Artist.ToLower().Contains(sub_string) || 
                                 s.Title.ToLower().Contains(sub_string) select s).ToList();
            txtSearch.Clear();
            Update(result);
        }

        private void Short_hits_Click(object sender, RoutedEventArgs e)
        {
            if (List_check() == false)
            {
                return;
            }
            List<Song> sorted;
            if (indicator_shortlist)
            {
                indicator_shortlist = false;
                sorted = (from s in _allSongs where s.Duration < 3.0 orderby s.Title select s).ToList();
            }
            else
            {
                indicator_shortlist = true;
                sorted = _allSongs;
            }
            Update(sorted);

        }

        private void Btn_groupBy_Click(object sender, RoutedEventArgs e)
        {
            if (List_check() == false)
            {
                return;
            }
            var groups = _allSongs.GroupBy(s => s.Artist);
            string msg = "Songs per artis:\n";
            foreach (var g in groups) {
                msg += $"{g.Key}: {g.Count()} songs\n";
            }
            MessageBox.Show(msg, "GroupBy Window");
        }
    }
}