using MovieApp.Constants;
using MovieApp.Helper;
using MovieApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp.DataBase
{
    public class MovieDetailPageDAO
    {
        static SQLiteAsyncConnection Database;
        public static readonly AsyncLazy<MovieDetailPageDAO> Instance = new AsyncLazy<MovieDetailPageDAO>(async () =>
        {
            var instance = new MovieDetailPageDAO();
            return instance;
        });

        public MovieDetailPageDAO()
        {
            Database = new SQLiteAsyncConnection(DataBaseConstant.DatabasePath, DataBaseConstant.Flags);
        }

        public Task<List<CastModel>> GetCastAsync()
        {
            return Database.Table<CastModel>().ToListAsync();
        }

        public Task<List<DirectorModel>> GetDirectorAsync()
        {
            return Database.Table<DirectorModel>().ToListAsync();
        }
        public Task<List<LastMovieModel>> GetLastMovieAsync()
        {
            return Database.Table<LastMovieModel>().ToListAsync();
        }
    }
}
