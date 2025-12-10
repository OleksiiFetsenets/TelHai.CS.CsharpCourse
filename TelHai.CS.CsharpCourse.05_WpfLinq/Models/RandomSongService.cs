namespace TelHai.CS.CsharpCourse._05_WpfLinq.Models
{
    /// <summary>
    /// Provides implementation of ISongService. 
    /// Generates a list of songs with random artists and titles. 
    /// Implemented using the Singleton design pattern.
    /// </summary>
    public class RandomSongService : ISongService
    {
        private Random _random;
        private readonly string[] _artists = { "Kerala Dust", "Shpongle", "Gaudi", "Icare Sandilas", "Juno Reactor", "Grouch in Dub", "Tijuana Cartel", "Thylacine" };
        private readonly string[] _songNames = { "Eden to Eden", "When Shall I be Free?", "Aisha", "Ages", "Navras", "Computer Language", "Over and Over", "Dokido" };

        private static RandomSongService? _instance;
        public static RandomSongService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new RandomSongService();
                }
                return _instance;
            }
        }

        private RandomSongService()
        {
            _random = new Random();
        }

        public List<Song> GenerateSongs(int count)
        {
            List<Song> list = new List<Song>();
            for (int i = 0; i < count; i++)
            {
                string randArtist = _artists[_random.Next(_artists.Length)];
                string randSong = _songNames[_random.Next(_songNames.Length)];

                // Duration calculation
                double duration = 2.0 + (_random.NextDouble() * (10.0 - 2.0));

                list.Add(new Song(randSong, randArtist, duration));
            }
            return list;
        }
    }
}