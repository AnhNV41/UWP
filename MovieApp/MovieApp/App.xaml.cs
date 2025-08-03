using MovieApp.DataProvider;
using MovieApp.Helper;
using MovieApp.Views;
using Xamarin.Forms;

namespace MovieApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            RegisterDependencies();

            MainPage = new NavigationPage(new MainPage());
            NavigationDispatcher.Instance.Initialize(MainPage.Navigation);
        }

        public void RegisterDependencies()
        {
            DependencyService.Register<ILiveMovieDataProvider, LiveMovieDataProviderInitialize>();
            DependencyService.Register<ILastMovieDataProvider, LastMovieDataProviderInitialize>();
            DependencyService.Register<ITopRatedDataProvider,TopRatedDataProviderInitialize>();
            DependencyService.Register<ICastDataProvider,CastDataProviderInitialize>();
            DependencyService.Register<IDirectorDataProvider, DirectorDataProviderInitialize>();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
