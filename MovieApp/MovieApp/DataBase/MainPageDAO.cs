using MovieApp.Constants;
using MovieApp.Helper;
using MovieApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieApp.DataBase
{
    public class MainPageDAO
    {
        static SQLiteAsyncConnection Database;
        public static readonly AsyncLazy<MainPageDAO> Instance = new AsyncLazy<MainPageDAO>(async () =>
        {
            var instance = new MainPageDAO();
            CreateTableResult resultLiveMovie = await Database.CreateTableAsync<LiveMovieModel>();
            CreateTableResult resultLastMovie = await Database.CreateTableAsync<LastMovieModel>();
            CreateTableResult resultTopRated = await Database.CreateTableAsync<TopRatedModel>();
            CreateTableResult resultCast = await Database.CreateTableAsync<CastModel>();
            CreateTableResult resultDirector = await Database.CreateTableAsync<DirectorModel>();

            return instance;
        });

        public MainPageDAO()
        {
            Database = new SQLiteAsyncConnection(DataBaseConstant.DatabasePath, DataBaseConstant.Flags);
        }

        #region Standard query by SQLite method
        public Task<List<LiveMovieModel>> GetLiveMovieAsync()
        {
            return Database.Table<LiveMovieModel>().ToListAsync();
        }

        public Task<List<LastMovieModel>> GetLastMovieAsync()
        {
            return Database.Table<LastMovieModel>().ToListAsync();
        }

        public Task<List<TopRatedModel>> GetTopRatedAsync()
        {
            return Database.Table<TopRatedModel>().ToListAsync();
        }

        public Task<int> SaveLiveMovieAsync(LiveMovieModel item)
        {
            if (item.ID != 0)
            {
                return Database.UpdateAsync(item);
            }
            else
            {
                return Database.InsertAsync(item);
            }
        }

        public Task<int> SaveLastMovieAsync(LastMovieModel item)
        {
            if (item.ID != 0)
            {
                return Database.UpdateAsync(item);
            }
            else
            {
                return Database.InsertAsync(item);
            }
        }

        public Task<int> SaveTopRatedAsync(TopRatedModel item)
        {
            if (item.ID != 0)
            {
                return Database.UpdateAsync(item);
            }
            else
            {
                return Database.InsertAsync(item);
            }
        }

        public Task<int> SaveCastAsync(CastModel item)
        {
            if (item.ID != 0)

            {
                return Database.UpdateAsync(item);
            }
            else
            {
                return Database.InsertAsync(item);
            }
        }

        public Task<int> SaveDirectorAsync(DirectorModel item)
        {
            if (item.ID != 0)

            {
                return Database.UpdateAsync(item);
            }
            else
            {
                return Database.InsertAsync(item);
            }
        }
        #endregion

        #region Multi records query by SQLite methos
        public async Task SaveMultiLiveMovieAsync(List<LiveMovieModel> ListLiveMovieItem)
        {
            Task<int> temp;
            foreach (var item in ListLiveMovieItem)
            {
              temp = SaveLiveMovieAsync(item);
            }
           
        }

        public async Task SaveMultiLastMovieAsync(List<LastMovieModel> ListLastMovieItem)
        {
            Task<int> temp;
            foreach (var item in ListLastMovieItem)
            {
                temp = SaveLastMovieAsync(item);
            }
        }

        public async Task SaveMultiTopRatedAsync(List<TopRatedModel> ListTopRatedItem)
        {
            Task<int> temp;
            foreach (var item in ListTopRatedItem)
            {
                temp = SaveTopRatedAsync(item);
            }
        }

        public async Task SaveMultiCastAsync(List<CastModel> ListCastItem)
        {
            Task<int> temp;
            foreach (var item in ListCastItem)
            {
                temp = SaveCastAsync(item);
            }
        }

        public async Task SaveMultiDirectorAsync(List<DirectorModel> ListDirectorItem)
        {
            Task<int> temp;
            foreach (var item in ListDirectorItem)
            {
                temp = SaveDirectorAsync(item);
            }
        }
        #endregion
    }
}
