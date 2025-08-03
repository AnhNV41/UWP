using MovieApp.Constants;
using MovieApp.Helper;
using MovieApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieApp.DataBase
{
    public class TopRatedPageDAO
    {
        static SQLiteAsyncConnection Database;
        public static readonly AsyncLazy<TopRatedPageDAO> Instance = new AsyncLazy<TopRatedPageDAO>(async () =>
        {
            var instance = new TopRatedPageDAO();
            return instance;
        });

        public TopRatedPageDAO()
        {
            Database = new SQLiteAsyncConnection(DataBaseConstant.DatabasePath, DataBaseConstant.Flags);
        }

        public Task<List<TopRatedModel>> GetTopRatedAsync()
        {
            return Database.Table<TopRatedModel>().ToListAsync();
        }
    }
}
