using MovieApp.Helper;
using Xamarin.Forms;

namespace MovieApp.DisplayModel
{
    public class DisplayLiveMovieModel
    {
        public ImageSource ImageSource { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public Color Color { get; set; }
        public Command MovieDetailTapCommand
        {
            get
            {
                return new Command(() =>
                {
                    NavigationToMovieDetailPage();
                });
            }
        }
        private void NavigationToMovieDetailPage()

        {
            NavigationDispatcher.Instance.NavigationPage("MovieDetailPage");
        }
    }
}
