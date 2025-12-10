namespace TelHai.CS.CsharpCourse._05_WpfLinq.Models
{
    public class Song
    {
        /// <summary>
        /// Represents a song entity in the application.
        /// Contains properties for Title, Artist, and Duration.
        ///</summary>
        public string Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public double Duration { get; set; }

        public Song(string title, string artist, double duration)
        {
            Id = Guid.NewGuid().ToString();
            Title = title;
            Artist = artist;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"{Artist} | {Title} | {Duration:F2} mins";
        }
    }
}
