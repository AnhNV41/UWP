using MovieApp.Constants;
using MovieApp.Helper;
using MovieApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieApp.DataBase
{
    public class LatestMoviePageDAO
    {
        static SQLiteAsyncConnection Database;
        public static readonly AsyncLazy<LatestMoviePageDAO> Instance = new AsyncLazy<LatestMoviePageDAO>(async () =>
        {
            var instance = new LatestMoviePageDAO();
            return instance;
        });

        public LatestMoviePageDAO()
        {
            Database = new SQLiteAsyncConnection(DataBaseConstant.DatabasePath, DataBaseConstant.Flags);
        }

        public Task<List<LastMovieModel>> GetLastMovieAsync()
        {
            return Database.Table<LastMovieModel>().ToListAsync();
        }
    }
}
