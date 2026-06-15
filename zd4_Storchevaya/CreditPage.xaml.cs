using System;
using Microsoft.Maui.Controls;

namespace zd4_Storchevaya
{
    public partial class CreditPage : ContentPage
    {
        public CreditPage()
        {
            InitializeComponent();

            // изменение значения слайдера (процентная ставка)
            RateSlider.ValueChanged += (s, e) =>
            {
                RateLabel.Text = $"{e.NewValue:F0}%";
                Calculate();
            };

            SumEntry.TextChanged += (s, e) => Calculate();
            TermEntry.TextChanged += (s, e) => Calculate();
            PaymentTypePicker.SelectedIndexChanged += (s, e) => Calculate();
        }

        // Проверяет, является ли строка валидным положительным числом
        private bool IsValidPositiveNumber(string text, out double value)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                value = 0;
                return false;
            }

            if (!double.TryParse(text, out value))
            {
                value = 0;
                return false;
            }

            if (value <= 0)
            {
                value = 0;
                return false;
            }

            return true;
        }

        // Проверяет, является ли строка валидным положительным целым числом (для срока кредита)
        private bool IsValidPositiveInteger(string text, out int value)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                value = 0;
                return false;
            }

            if (!int.TryParse(text, out value))
            {
                value = 0;
                return false;
            }

            if (value <= 0)
            {
                value = 0;
                return false;
            }

            return true;
        }

        // Проверяет, можно ли выполнить расчет (все поля заполнены корректно)
        private bool CanCalculate()
        {
            if (!double.TryParse(SumEntry.Text, out double sum) || sum <= 0)
                return false;

            if (!int.TryParse(TermEntry.Text, out int months) || months <= 0)
                return false;

            if (PaymentTypePicker.SelectedIndex == -1)
                return false;

            return true;
        }

        // Основной метод расчета кредита
        private void Calculate()
        {
            if (!CanCalculate())
            {
                ClearResults();
                return;
            }

            double.TryParse(SumEntry.Text, out double sum);
            int.TryParse(TermEntry.Text, out int months);

            double monthlyRate = RateSlider.Value / 100 / 12;
            double total = 0;

            if (PaymentTypePicker.SelectedIndex == 0)
            {
                double pow = Math.Pow(1 + monthlyRate, months);
                double annuity = monthlyRate * pow / (pow - 1);
                double monthly = sum * annuity;

                MonthlyLabel.Text = $"Ежемесячный платеж: {monthly:F2} руб.";
                total = monthly * months;
            }
            else
            {
                MonthlyLabel.Text = "Ежемесячный платеж: ";

                double remaining = sum;
                double principalPart = sum / months;

                for (int i = 0; i < months; i++)
                {
                    double interestPart = remaining * monthlyRate;
                    double payment = principalPart + interestPart;
                    total += payment;
                    remaining -= principalPart;
                }
            }

            TotalLabel.Text = $"Общая сумма: {total:F2} руб.";
            OverpayLabel.Text = $"Переплата: {total - sum:F2} руб.";
            SaveCurrentData();
        }

        // Очищает все поля результатов
        private void ClearResults()
        {
            MonthlyLabel.Text = "Ежемесячный платеж: ______";
            TotalLabel.Text = "Общая сумма: ______";
            OverpayLabel.Text = "Переплата: ______";
        }

        // Загружает сохраненные данные пользователя в поля ввода
        public void LoadUserData(UserData user)
        {
            if (!string.IsNullOrEmpty(user.LastSum))
                SumEntry.Text = user.LastSum;

            if (!string.IsNullOrEmpty(user.LastTerm))
                TermEntry.Text = user.LastTerm;

            PaymentTypePicker.SelectedIndex = user.LastPaymentType;
            RateSlider.Value = user.LastRate;
        }

        // Сохраняет текущие данные кредитного калькулятора
        private void SaveCurrentData()
        {
            var mainPage = Parent as MainTabbedPage;
            mainPage?.SaveCurrentUserData(
                SumEntry.Text ?? "",
                TermEntry.Text ?? "",
                PaymentTypePicker.SelectedIndex,
                RateSlider.Value
            );
        }

        // Показывает информацию о выбранном виде платежа и максимальной ставке
        private async void OnStaticClicked(object sender, EventArgs e)
        {
            // Выбранный вид платежа
            string paymentType = PaymentTypePicker.SelectedIndex == 0 ? "Аннуитетный" : "Дифференцированный";

            string description = "";
            if (PaymentTypePicker.SelectedIndex == 0)
            {
                description = "это платеж, который остается неизменным на протяжении всего срока кредита. " +
                              "Он включает часть основного долга и проценты. В начале срока большая часть платежа уходит на проценты, " +
                              "а к концу — на основной долг. Удобен для планирования бюджета, но переплата больше.";
            }
            else
            {
                description = "это платеж, который постепенно уменьшается. " +
                              "Основной долг выплачивается равными частями, а проценты начисляются на остаток. " +
                              "В начале срока платежи больше, а в конце — меньше. Переплата меньше, но первые платежи тяжелее.";
            }

            double maxRate = RateSlider.Maximum;
            await DisplayAlert("Информация о платеже",
                $"Выбранный вид платежа: {paymentType}\n\n" +
                $" {description}\n\n" +
                $"Максимальная процентная ставка: {maxRate}%",
                "OK");
        }
    }
}