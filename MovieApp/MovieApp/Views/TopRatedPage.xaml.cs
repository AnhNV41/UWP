using MovieApp.ViewModels;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MovieApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TopRatedPage : ContentPage
    {
        public TopRatedPage()
        {
            InitializeComponent();
            BindingContext = new TopRatedPageViewModel();
        }
    }
}