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
    public class TopRatedPageViewModel : ViewModelBase
    {
        private List<TopRatedModel> TopRatedList { get; set; }

        public ObservableCollection<DisplayTopRatedModel> DisplayTopRatedList { get; set; }

        public TopRatedPageViewModel()
        {
            DisplayTopRatedList = new ObservableCollection<DisplayTopRatedModel>();
            DataBaseConnecting();
        }
        private async void DataBaseConnecting()
        {

            TopRatedPageDAO database = await TopRatedPageDAO.Instance;

            TopRatedList = await database.GetTopRatedAsync();
            if (TopRatedList != null)
            {
                foreach (var item in TopRatedList)
                {
                    DisplayTopRatedList.Add(new DisplayTopRatedModel
                    { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title });
                }
            }
        }
    }
}
