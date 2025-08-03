using MovieApp.Constants;
using MovieApp.Helper;
using MovieApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieApp.DataBase
{
    public class CastDirectorPageDAO
    {
        static SQLiteAsyncConnection Database;
        public static readonly AsyncLazy<CastDirectorPageDAO> Instance = new AsyncLazy<CastDirectorPageDAO>(async () =>
        {
            var instance = new CastDirectorPageDAO();
            return instance;
        });

        public CastDirectorPageDAO()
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
    }
}
