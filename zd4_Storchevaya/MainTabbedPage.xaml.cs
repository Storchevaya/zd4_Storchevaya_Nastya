using Microsoft.Maui.Controls;

namespace zd4_Storchevaya
{
    public partial class MainTabbedPage : TabbedPage
    {
        private string _currentUser = "";

        public MainTabbedPage()
        {
            InitializeComponent();
        }

        public void SetUserData(string username)
        {
            _currentUser = username;
            Title = $"Добро пожаловать, {username}"; // Отображается в заголовке
            LoadUserData();
        }

        // Загружает сохраненные данные пользователя для кредитного калькулятора
        private void LoadUserData()
        {
            var user = UserDatabase.FindUser(_currentUser);
            if (user == null) return;

            var creditPage = Children[0] as CreditPage;
            creditPage?.LoadUserData(user);
        }

        // Сохраняет данные кредитного калькулятора для текущего пользователя
        public void SaveCurrentUserData(string sum, string term, int paymentType, double rate)
        {
            var user = UserDatabase.FindUser(_currentUser);
            if (user != null)
            {
                user.LastSum = sum;
                user.LastTerm = term;
                user.LastPaymentType = paymentType;
                user.LastRate = rate;
                UserDatabase.SaveUser(user);
            }
        }
    }
}