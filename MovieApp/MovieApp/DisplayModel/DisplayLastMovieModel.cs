using MovieApp.Helper;
using Xamarin.Forms;

namespace MovieApp.DisplayModel
{
    public class DisplayLastMovieModel
    {
        public ImageSource ImageSource { get; set; }
        public ImageSource TrailerImageSource { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Time { get; set; }
        public string Code { get; set; }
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
            NavigationDispatcher.Instance.NavigationPage("MovieDetailPage", Code.ToString());
        }
    }
}
