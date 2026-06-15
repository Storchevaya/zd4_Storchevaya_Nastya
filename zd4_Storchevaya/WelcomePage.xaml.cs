using System;
using Microsoft.Maui.Controls;

namespace zd4_Storchevaya
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
            LoadRememberedUser();
        }

        // Если пользователь был запомнен, автоматически заполняет имя
        private void LoadRememberedUser()
        {
            string rememberedUser = Preferences.Get("RememberedUser", "");
            if (!string.IsNullOrEmpty(rememberedUser))
            {
                UsernameEntry.Text = rememberedUser;
                RememberCheckBox.IsChecked = true;
            }
        }

        // Проверка введенных данных, регистрация нового пользователя или вход существующего
        private async void OnSignInClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry?.Text ?? "";
            string password = PasswordEntry?.Text ?? "";

            if (string.IsNullOrWhiteSpace(username))
            {
                await DisplayAlertAsync("Ошибка", "Введите имя пользователя!", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlertAsync("Ошибка", "Введите пароль!", "OK");
                return;
            }

            var existingUser = UserDatabase.FindUser(username);

            if (existingUser == null)
            {
                var newUser = new UserData
                {
                    Username = username,
                    Password = password
                };
                UserDatabase.SaveUser(newUser);
                await DisplayAlertAsync("Регистрация", $"Пользователь {username} зарегистрирован!", "OK");
            }
            else
            {
                if (existingUser.Password != password)
                {
                    await DisplayAlertAsync("Ошибка", "Неверный пароль!", "OK");
                    return;
                }
            }

            if (RememberCheckBox.IsChecked)
            {
                Preferences.Set("RememberedUser", username);
            }
            else
            {
                Preferences.Remove("RememberedUser");
            }

            var mainPage = new MainTabbedPage();
            mainPage.SetUserData(username);
            mainPage.CurrentPage = mainPage.Children[1]; // 1 = вкладка Курсы
            await Navigation.PushAsync(mainPage);
        }

        // Запрашивает имя пользователя и показывает его пароль
        private async void OnForgotTapped(object sender, TappedEventArgs e)
        {
            string username = await DisplayPromptAsync(
                "Восстановление пароля",
                "Введите ваше имя пользователя:",
                "OK", "Отмена"
            ) ?? "";

            if (string.IsNullOrWhiteSpace(username))
                return;

            var user = UserDatabase.FindUser(username);

            if (user == null)
            {
                await DisplayAlertAsync("Ошибка", $"Пользователь {username} не найден!", "OK");
            }
            else
            {
                await DisplayAlertAsync("Ваш пароль", $"Пароль для {username}: {user.Password}", "OK");
            }
        }
    }
}