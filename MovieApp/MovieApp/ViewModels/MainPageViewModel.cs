using MovieApp.Constants;
using MovieApp.DataBase;
using MovieApp.DisplayModel;
using MovieApp.Helper;
using MovieApp.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MovieApp.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        #region Properties
        private List<LiveMovieModel> LiveMovieList { get; set; }
        private List<LastMovieModel> LastMovieList { get; set; }
        private List<TopRatedModel> TopRatedList { get; set; }
        public ObservableCollection<DisplayLiveMovieModel> DisplayLiveMovieList { get; set; }
        public ObservableCollection<DisplayLastMovieModel> DisplayLastMovieList { get; set; }
        public ObservableCollection<DisplayTopRatedModel> DisplayTopRated { get; set; }

        public ILiveMovieDataProvider LiveMovie;
        public ILastMovieDataProvider LastMovie;
        public ITopRatedDataProvider TopRated;
        public ICastDataProvider Cast;
        public IDirectorDataProvider Director;

        public Color _backgroundColor { get; set; }
        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                if (value == _backgroundColor)
                    return;
                _backgroundColor = value;
                OnPropertyChanged("BackgroundColor");
            }
        }

        public Brush _firstSelectedColor { get; set; }
        public Brush FirstSelectedColor
        {
            get { return _firstSelectedColor; }
            set
            {
                if (value == _firstSelectedColor)
                    return;
                _firstSelectedColor = value;
                OnPropertyChanged("FirstSelectedColor");
            }
        }

        public Brush _secondSelectedColor { get; set; }
        public Brush SecondSelectedColor
        {
            get { return _secondSelectedColor; }
            set
            {
                if (value == _secondSelectedColor)
                    return;
                _secondSelectedColor = value;
                OnPropertyChanged("SecondSelectedColor");
            }
        }

        public Brush _thirdSelectedColor { get; set; }
        public Brush ThirdSelectedColor
        {
            get { return _thirdSelectedColor; }
            set
            {
                if (value == _thirdSelectedColor)
                    return;
                _thirdSelectedColor = value;
                OnPropertyChanged("ThirdSelectedColor");
            }
        }

        public Brush _fourthSelectedColor { get; set; }
        public Brush FourthSelectedColor
        {
            get { return _fourthSelectedColor; }
            set
            {
                if (value == _fourthSelectedColor)
                    return;
                _fourthSelectedColor = value;
                OnPropertyChanged("FourthSelectedColor");
            }
        }

        public Brush _fifthSelectedColor { get; set; }
        public Brush FifthSelectedColor
        {
            get { return _fifthSelectedColor; }
            set
            {
                if (value == _fifthSelectedColor)
                    return;
                _fifthSelectedColor = value;
                OnPropertyChanged("FifthSelectedColor");
            }
        }

        public DisplayLastMovieModel _selectedLatestMovie { get; set; }
        public DisplayLastMovieModel SelectedLastestMovie
        {
            get { return _selectedLatestMovie; }
            set
            {
                if (value == _selectedLatestMovie)
                    return;
                _selectedLatestMovie = value;
                OnPropertyChanged("SelectedLastestMovie");
            }
        }

        public DisplayLiveMovieModel _selectedLiveMovie { get; set; }
        public DisplayLiveMovieModel SelectedLiveMovie
        {
            get { return _selectedLiveMovie; }
            set
            {
                if (value == _selectedLiveMovie)
                    return;
                _selectedLiveMovie = value;
                BackgroundColor = _selectedLiveMovie.Color;
                ChangeSelectedColor(SelectedLiveMovie);
                OnPropertyChanged("SelectedLiveMovie");
            }
        }

        #endregion

        public MainPageViewModel() : this(DependencyService.Get<ILiveMovieDataProvider>(), DependencyService.Get<ILastMovieDataProvider>(), DependencyService.Get<ITopRatedDataProvider>(), DependencyService.Get<ICastDataProvider>(), DependencyService.Get<IDirectorDataProvider>())
        {
            DisplayLiveMovieList = new ObservableCollection<DisplayLiveMovieModel>();
            DisplayLastMovieList = new ObservableCollection<DisplayLastMovieModel>();
            DisplayTopRated = new ObservableCollection<DisplayTopRatedModel>();
            FirstSelectedColor = Color.FromHex("#2496FF");
            SecondSelectedColor = Color.FromHex("#474747");
            ThirdSelectedColor = Color.FromHex("#474747");
            FourthSelectedColor = Color.FromHex("#474747");
            FifthSelectedColor = Color.FromHex("#474747");
            DataBaseConnecting();
        }

        public MainPageViewModel(ILiveMovieDataProvider parLiveMovieData, ILastMovieDataProvider parLastMovieData, ITopRatedDataProvider parTopRatedData, ICastDataProvider parCastData, IDirectorDataProvider parDirectorData)
        {
            LiveMovie = parLiveMovieData;
            LastMovie = parLastMovieData;
            TopRated = parTopRatedData;
            Cast = parCastData;
            Director = parDirectorData;
            if (!IsExist())
            {
                CreateDataBase(LiveMovie.ProvideInfor(), LastMovie.ProvideInfor(), TopRated.ProvideInfor(), Cast.ProvideInfor(), Director.ProvideInfor());
            }
        }

        #region Command

        public Command AllLatestMovieTapCommand
        {
            get
            {
                return new Command(() =>
                {
                    NavigationToLatestMoviePage();
                });
            }
        }

        public Command AllTopRatedTapCommand
        {
            get
            {
                return new Command(() =>
                {
                    NavigationToTopRatedPage();
                });
            }
        }

        #endregion

        #region Method
        private bool IsExist()
        {
            return File.Exists(DataBaseConstant.DatabasePath);
        }

        private async void CreateDataBase(List<LiveMovieModel> temp, List<LastMovieModel> tempLastMovie, List<TopRatedModel> tempTopRated, List<CastModel> tempCast, List<DirectorModel> tempDirector)
        {
            MainPageDAO database = await MainPageDAO.Instance;

            Task t1 = database.SaveMultiLiveMovieAsync(temp);
            Task t2 = database.SaveMultiLastMovieAsync(tempLastMovie);
            Task t3 = database.SaveMultiTopRatedAsync(tempTopRated);
            Task t4 = database.SaveMultiCastAsync(tempCast);
            Task t5 = database.SaveMultiDirectorAsync(tempDirector);
            await Task.WhenAll(t1, t2, t3, t4, t5);
        }

        private void NavigationToLatestMoviePage()
        {
            NavigationDispatcher.Instance.NavigationPage("LatestMoviePage");
        }

        private void NavigationToTopRatedPage()

        {
            NavigationDispatcher.Instance.NavigationPage("TopRatedPage");
        }

        private async void DataBaseConnecting()
        {

            MainPageDAO database = await MainPageDAO.Instance;

            LiveMovieList = await database.GetLiveMovieAsync();
            LastMovieList = await database.GetLastMovieAsync();
            TopRatedList = await database.GetTopRatedAsync();
            if (LiveMovieList != null)
            {
                foreach (var item in LiveMovieList)
                {
                    DisplayLiveMovieList.Add(new DisplayLiveMovieModel
                    { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title, Color = Color.FromHex(item.Color) });
                }
            }
            BackgroundColor = DisplayLiveMovieList.ElementAt(0).Color;
            if (LastMovieList != null)
            {
                foreach (var item in LastMovieList)
                {
                    DisplayLastMovieList.Add(new DisplayLastMovieModel
                    { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title, Code = item.Code.ToString() });
                }
            }
            if (TopRatedList != null)
            {
                foreach (var item in TopRatedList)
                {
                    DisplayTopRated.Add(new DisplayTopRatedModel
                    { ImageSource = ImageSource.FromResource(item.ImagePath, typeof(ImageResourceExtension).GetTypeInfo().Assembly), Title = item.Title, Time = item.Time, Category = item.Category });
                }
            }
        }

        private void ChangeSelectedColor(DisplayLiveMovieModel selectedLiveMovie)
        {
            switch (DisplayLiveMovieList.IndexOf(selectedLiveMovie))
            {
                case 0:
                    FirstSelectedColor = Color.FromHex("#2496FF");
                    SecondSelectedColor = Color.FromHex("#474747");
                    ThirdSelectedColor = Color.FromHex("#474747");
                    FourthSelectedColor = Color.FromHex("#474747");
                    FifthSelectedColor = Color.FromHex("#474747");
                    break;
                case 1:
                    FirstSelectedColor = Color.FromHex("#474747");
                    SecondSelectedColor = Color.FromHex("#2496FF");
                    ThirdSelectedColor = Color.FromHex("#474747");
                    FourthSelectedColor = Color.FromHex("#474747");
                    FifthSelectedColor = Color.FromHex("#474747");
                    break;
                case 2:
                    FirstSelectedColor = Color.FromHex("#474747");
                    SecondSelectedColor = Color.FromHex("#474747");
                    ThirdSelectedColor = Color.FromHex("#2496FF");
                    FourthSelectedColor = Color.FromHex("#474747");
                    FifthSelectedColor = Color.FromHex("#474747");
                    break;
                case 3:
                    FirstSelectedColor = Color.FromHex("#474747");
                    SecondSelectedColor = Color.FromHex("#474747");
                    ThirdSelectedColor = Color.FromHex("#474747");
                    FourthSelectedColor = Color.FromHex("#2496FF");
                    FifthSelectedColor = Color.FromHex("#474747");
                    break;
                case 4:
                    FirstSelectedColor = Color.FromHex("#474747");
                    SecondSelectedColor = Color.FromHex("#474747");
                    ThirdSelectedColor = Color.FromHex("#474747");
                    FourthSelectedColor = Color.FromHex("#474747");
                    FifthSelectedColor = Color.FromHex("#2496FF");
                    break;
            }
        }
        #endregion
    }
}
