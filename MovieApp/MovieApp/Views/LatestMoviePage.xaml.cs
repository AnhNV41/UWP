using MovieApp.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MovieApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LatestMoviePage : ContentPage
    {
        public LatestMoviePage()
        {
            InitializeComponent();
            BindingContext = new LatestMoviePageViewModel();
        }
    }
}