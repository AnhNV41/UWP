using MovieApp.Helper;
using MovieApp.UWP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(CustomFrame), typeof(MyFrameRenderer))]
namespace MovieApp.UWP
{
    public class MyFrameRenderer : FrameRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Frame> e)
        {
            base.OnElementChanged(e);

            if (Control != null)
            {
                // Control.BorderThickness = new Windows.UI.Xaml.Thickness(0, 0, 0, 0);
                Control.CornerRadius = new Windows.UI.Xaml.CornerRadius(18, 18, 0, 0);
            }
        }
    }
}
