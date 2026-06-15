using Microsoft.Maui.Controls;

namespace zd4_Storchevaya
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            var navigationPage = new NavigationPage(new WelcomePage())
            {
                BarBackgroundColor = Color.FromArgb("#2C3E50"),
                BarTextColor = Color.FromArgb("#FFFFFF")
            };

            MainPage = navigationPage;
        }
    }
}