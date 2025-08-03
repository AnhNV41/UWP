using MovieApp.Views;
using System;
using Xamarin.Forms;

namespace MovieApp.Helper
{
    public class NavigationDispatcher
    {
        private static NavigationDispatcher _instance;

        private INavigation _navigation;

        public static NavigationDispatcher Instance =>
            _instance ?? (_instance = new NavigationDispatcher());

        public INavigation Navigation => _navigation ?? throw new Exception("NavigationDispatcher is not initialized");

        public void Initialize(INavigation navigation)
        {
            _navigation = navigation;
        }
        public void NavigationPage(params string[] ParamList)
        {
            switch (ParamList[0])
            {
                case "MainPage":
                    NavigationDispatcher.Instance.Navigation.PushAsync(new MainPage());
                    break;
                case "MovieDetailPage":
                    NavigationDispatcher.Instance.Navigation.PushAsync(new MovieDetailPage(ParamList));
                    break;
                case "LatestMoviePage":
                    NavigationDispatcher.Instance.Navigation.PushAsync(new LatestMoviePage());
                    break;
                case "TopRatedPage":
                    NavigationDispatcher.Instance.Navigation.PushAsync(new TopRatedPage());
                    break;
                case "CastDirectorPage":
                    NavigationDispatcher.Instance.Navigation.PushAsync(new CastDirectorPage(ParamList));
                    break;
            }
        }

    }
}
