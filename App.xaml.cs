using Microsoft.Extensions.DependencyInjection;

namespace zd4_Storchevaya
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Устанавливаем TabbedPage как главную страницу приложения
            MainPage = new MainTabbedPage();
        }
    }
}