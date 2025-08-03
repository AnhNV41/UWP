using MovieApp.DataBase;
using MovieApp.DisplayModel;
using MovieApp.Helper;
using MovieApp.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Xamarin.CommunityToolkit.Core;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace MovieApp.ViewModels
{
    public class MovieDetailPageViewModel : ViewModelBase
    {
        #region Properties
        private List<CastModel> CastList { get; set; }
        private List<DirectorModel> DirectorList { get; set; }
        private List<LastMovieModel> LatestMovieList { get; set; }
        public ObservableCollection<DisplayLastMovieModel> DisplayLatestMovieList { get; private set; }
        public ObservableCollection<DisplayCastDirectorModel> CastDirectorList { get; set; }
        private ImageSource _trailerLatestMovie { get; set; }
        public ImageSource TrailerLatestMovie
        {
            get { return _trailerLatestMovie; }
            set
            {
                if (value == _trailerLatestMovie)
                    return;
                _trailerLatestMovie = value;
                OnPropertyChanged("TrailerLatestMovie");
            }
        }

        private MediaSource _trailerMediaSource { get; set; }
        public MediaSource TrailerMediaSource
        {
            get { return _trailerMediaSource; }
            set
            {
                if (value == _trailerMediaSource)
                    return;
                _trailerMediaSource = value;
                OnPropertyChanged("TrailerMediaSource");
            }
        }

        public string _title { get; private set; }
        public string Title
        {
            get { return _title; }
            set
            {
                if (value == _title)
                    return;
                _title = value;
                OnPropertyChanged("Title");
            }
        }
        private string Index { get; set; }
        private bool _isPlay { get; set; }
        public bool IsPlay
        {
            get { return _isPlay; }
            set
            {
                if (value == _isPlay)
                    return;
                _isPlay = value;
                OnPropertyChanged("IsPlay");
            }
        }

        private bool _isBegin { get; set; }
        public bool IsBegin
        {
            get { return _isBegin; }
            set
            {
                if (value == _isBegin)
                    return;
                _isBegin = value;
                OnPropertyChanged("IsBegin");
            }
        }
        private Brush _castColor { get; set; }
        public Brush CastColor
        {
            get { return _castColor; }
            set
            {
                if (value == _castColor)
                    return;
                _castColor = value;
                OnPropertyChanged("CastColor");
            }
        }

        private Brush _directorColor { get; set; }
        public Brush DirectorColor
        {
            get { return _directorColor; }
            set
            {
                if (value == _directorColor)
                    return;
                _directorColor = value;
                OnPropertyChanged("DirectorColor");
            }
        }

        private Color _castTextColor { get; set; }
        public Color CastTextColor
        {
            get { return _castTextColor; }
            set
            {
                if (value == _castTextColor)
                    return;
                _castTextColor = value;
                OnPropertyChanged("CastTextColor");
            }
        }

        private Color _directorTextColor { get; set; }
        public Color DirectorTextColor
        {
            get { return _directorTextColor; }
            set
            {
                if (value == _directorTextColor)
                    return;
                _directorTextColor = value;
                OnPropertyChanged("DirectorTextColor");
            }
        }
        #endregion

        public MovieDetailPageViewModel(params string[] ParamList)
        {
            CastDirectorList = new ObservableCollection<DisplayCastDirectorModel>();
            DisplayLatestMovieList = new ObservableCollection<DisplayLastMovieModel>();
            DataBaseConnecting();
            CastColor = Color.FromHex("#2496FF");
            DirectorColor = Color.FromHex("#1A1A1A");
            CastTextColor = Color.FromHex("#FFFFFF");
            DirectorTextColor = Color.FromHex("#B7BBC6");
            IsBegin = true;
            IsPlay = false;
            Index = ParamList[1];
        }

        #region Command
        public Command CastCommand
        {
            get
            {
                return new Command(() =>
                {
                    CastSelected();
                });
            }
        }

        public Command DirectorCommand
        {
            get
            {
                return new Command(() =>
                {
                    DirectorSelected();
                });
            }
        }

        public Command PlayCommand
        {
            get
            {
                return new Command(() =>
                {
                    VideoPlay();
                });
            }
        }

        public Command TapCommand
        {
            get
            {
                return new Command(() =>
                {
                    NavigateToCastDirectorPage();
                });
            }
        }

        public Command ShareCommand
        {
            get
            {
                return new Command(() =>
                {
                    ShowPopup();
                });
            }
        }

        public Command BackCommand
        {
            get
            {
                return new Command(() =>
                {
                    NavigationDispatcher.Instance.NavigationPage("MainPage");
                });
            }
        }
        #endregion

        #region Method
        public async void ShowPopup()
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                string action = await App.Current.MainPage.DisplayActionSheet("Share Option", "Cancel", null, "Facebook", "Zalo", "Twitter", "Instagram");
            });
        }
        private void CastSelected()
        {
            CastColor = Color.FromHex("#2496FF");
            DirectorColor = Color.FromHex("#1A1A1A");
            CastTextColor = Color.FromHex("#FFFFFF");
            DirectorTextColor = Color.FromHex("#B7BBC6");
            CastDirectorList.Clear();
            if (CastList != null)
            {
                foreach (var item in CastList)
                {
                    if (item.LatestMovieCode.ToString() == Index)
                    {
                        CastDirectorList.Add(new DisplayCastDirectorModel
                        { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title });
                    }
                }
            }
        }

        public void VideoPlay()
        {
            IsBegin = false;
            IsPlay = true;
        }

        private void DirectorSelected()
        {
            CastColor = Color.FromHex("#1A1A1A");
            DirectorColor = Color.FromHex("#2496FF");
            CastTextColor = Color.FromHex("#B7BBC6");
            DirectorTextColor = Color.FromHex("#FFFFFF");
            CastDirectorList.Clear();
            if (DirectorList != null)
            {
                foreach (var item in DirectorList)
                {
                    if (item.LatestMovieCode.ToString() == Index)
                    {
                        CastDirectorList.Add(new DisplayCastDirectorModel
                        { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title });
                    }
                }
            }
        }

        private void NavigateToCastDirectorPage()
        {
            NavigationDispatcher.Instance.NavigationPage("CastDirectorPage", Index);
        }

        private async void DataBaseConnecting()
        {
            MovieDetailPageDAO database = await MovieDetailPageDAO.Instance;

            CastList = await database.GetCastAsync();
            DirectorList = await database.GetDirectorAsync();
            LatestMovieList = await database.GetLastMovieAsync();
            Display();
        }

        private void Display()
        {
            if (CastList != null)
            {
                foreach (var item in CastList)
                {
                    if (item.LatestMovieCode.ToString() == Index)
                    {
                        CastDirectorList.Add(new DisplayCastDirectorModel
                        { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title });
                    }
                }
            }

            if (LatestMovieList != null)
            {
                foreach (var item in LatestMovieList)
                {
                    if (item.Code.ToString() == Index)
                    {
                        DisplayLatestMovieList.Add(new DisplayLastMovieModel
                        {
                            ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly),
                            TrailerImageSource = ImageSource.FromResource(item.TrailerImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly),
                            Title = item.Title,
                            Content = item.Content,
                            Time = item.Time,
                        });
                        TrailerLatestMovie = ImageSource.FromResource(item.TrailerImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly);
                        TrailerMediaSource = MediaSource.FromUri(item.TrailerMediaSource);
                        Title = item.Title;
                    }
                }
            }
        }
        #endregion
    }
}
