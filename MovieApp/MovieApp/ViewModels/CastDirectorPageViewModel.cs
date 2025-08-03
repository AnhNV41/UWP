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
    public class CastDirectorPageViewModel : ViewModelBase
    {
        private List<CastModel> CastList { get; set; }
        private List<DirectorModel> DirectorList { get; set; }
        public ObservableCollection<DisplayCastDirectorModel> DisplayCastDirectorList { get; set; }

        private string Index { get; set; }

        public CastDirectorPageViewModel(params string[] ParamList)
        {
            Index = ParamList[1];
            DisplayCastDirectorList = new ObservableCollection<DisplayCastDirectorModel>();
            DataBaseConnecting();
        }

        private async void DataBaseConnecting()
        {
            CastDirectorPageDAO database = await CastDirectorPageDAO.Instance;

            CastList = await database.GetCastAsync();
            DirectorList = await database.GetDirectorAsync();
            if (CastList != null)
            {
                foreach (var item in CastList)
                {
                    if (item.LatestMovieCode.ToString() == Index)
                    {
                        DisplayCastDirectorList.Add(new DisplayCastDirectorModel
                        { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title });
                    }
                }
            }
            if (DirectorList != null)
            {
                foreach (var item in DirectorList)
                {
                    if (item.LatestMovieCode.ToString() == Index)
                    {
                        DisplayCastDirectorList.Add(new DisplayCastDirectorModel
                        { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title });
                    }
                }
            }
        }
    }
}
