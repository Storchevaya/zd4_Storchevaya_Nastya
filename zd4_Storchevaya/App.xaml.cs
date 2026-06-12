using Microsoft.Maui.Controls;

namespace zd4_Storchevaya
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new WelcomePage());
        }
    }
}