using SQLite;

namespace MovieApp.Models
{
    public class CastModel
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ImagePath { get; set; }
        public string Title { get; set; }
        public int LatestMovieCode { get; set; }
    }
}
