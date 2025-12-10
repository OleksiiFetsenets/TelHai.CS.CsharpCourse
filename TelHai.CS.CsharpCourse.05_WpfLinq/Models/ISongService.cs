namespace TelHai.CS.CsharpCourse._05_WpfLinq.Models
{
    public interface ISongService
    {
        /// <summary>
        /// Defines an interface for a class responsible for generating a list of songs.
        /// </summary>
        List<Song> GenerateSongs(int count);
    }
}