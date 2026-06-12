using System;
using Microsoft.Maui.Controls;

namespace zd4_Storchevaya
{
    public partial class CreditPage : ContentPage
    {
        public CreditPage()
        {
            InitializeComponent();

            RateSlider.ValueChanged += (s, e) =>
            {
                RateLabel.Text = $"{e.NewValue:F0}%";
                Calculate();
            };

            SumEntry.TextChanged += (s, e) => Calculate();
            TermEntry.TextChanged += (s, e) => Calculate();
            PaymentTypePicker.SelectedIndexChanged += (s, e) => Calculate();
        }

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
                MonthlyLabel.Text = "Ежемесячный платеж: ______ (дифференцированный)";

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

        private void ClearResults()
        {
            MonthlyLabel.Text = "Ежемесячный платеж: ______";
            TotalLabel.Text = "Общая сумма: ______";
            OverpayLabel.Text = "Переплата: ______";
        }

        public void LoadUserData(UserData user)
        {
            if (!string.IsNullOrEmpty(user.LastSum))
                SumEntry.Text = user.LastSum;

            if (!string.IsNullOrEmpty(user.LastTerm))
                TermEntry.Text = user.LastTerm;

            PaymentTypePicker.SelectedIndex = user.LastPaymentType;
            RateSlider.Value = user.LastRate;
        }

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
    }
}