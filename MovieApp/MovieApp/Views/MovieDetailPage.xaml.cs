using MovieApp.ViewModels;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MovieApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MovieDetailPage : ContentPage
    {
        public MovieDetailPage(params string[] ParamList)
        {
            InitializeComponent();
            BindingContext = new MovieDetailPageViewModel(ParamList);
        }
    }
}