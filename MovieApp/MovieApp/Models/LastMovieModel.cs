using SQLite;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace MovieApp.Models
{
    public class LastMovieModel
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ImagePath { get; set; }
        public string TrailerImagePath { get; set; }
        public string TrailerMediaSource { get; set; }
        public string Title { get; set; }
        public string Time { get; set; }
        public string Content { get; set; }
        public int Code { get; set; }
    }
}
