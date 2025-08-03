using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApp.Models
{
    public class LiveMovieModel
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ImagePath { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Color { get; set; }
    }
}
