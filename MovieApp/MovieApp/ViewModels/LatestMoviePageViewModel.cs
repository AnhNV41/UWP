using MovieApp.DataBase;
using MovieApp.DisplayModel;
using MovieApp.Helper;
using MovieApp.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Xamarin.Forms;

namespace MovieApp.ViewModels
{
    public class LatestMoviePageViewModel : ViewModelBase
    {
        private List<LastMovieModel> LastMovieList { get; set; }
        public ObservableCollection<DisplayLastMovieModel> DisplayLastMovieList { get; set; }

        public LatestMoviePageViewModel()
        {
            DisplayLastMovieList = new ObservableCollection<DisplayLastMovieModel>();
            DataBaseConnecting();
        }
        private async void DataBaseConnecting()
        {

            LatestMoviePageDAO database = await LatestMoviePageDAO.Instance;

            LastMovieList = await database.GetLastMovieAsync();
            if (LastMovieList != null)
            {
                foreach (var item in LastMovieList)
                {
                    DisplayLastMovieList.Add(new DisplayLastMovieModel
                    { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title, Code = item.Code.ToString() });
                }
            }
        }
    }
}
