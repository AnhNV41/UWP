using MovieApp.ViewModels;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MovieApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CastDirectorPage : ContentPage
    {
        public CastDirectorPage(params string[] ParamList)
        {
            InitializeComponent();
            BindingContext = new CastDirectorPageViewModel(ParamList);
        }
    }
}