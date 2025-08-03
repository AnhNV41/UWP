using SQLite;

namespace MovieApp.Models
{
    public class TopRatedModel
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ImagePath { get; set; }
        public string Title { get; set; }
        public string Time { get; set; }
        public string Category { get; set; }
    }
}
