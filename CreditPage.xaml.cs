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

        // Проверка, можно ли показывать результаты
        private bool CanCalculate()
        {
            // Проверяем сумму
            if (!double.TryParse(SumEntry.Text, out double sum) || sum <= 0)
            {
                return false;
            }

            // Проверяем срок
            if (!int.TryParse(TermEntry.Text, out int months) || months <= 0)
            {
                return false;
            }

            // Проверяем выбран ли вид платежа
            if (PaymentTypePicker.SelectedIndex == -1)
            {
                return false;
            }

            return true;
        }

        private void Calculate()
        {
            // Если данные не правильные - показываются пустые поля
            if (!CanCalculate())
            {
                ClearResults();
                return;
            }

            // Если дошли сюда - все данные корректны
            double.TryParse(SumEntry.Text, out double sum);
            int.TryParse(TermEntry.Text, out int months);

            double monthlyRate = RateSlider.Value / 100 / 12;
            double total = 0;

            // Аннуитетный платеж
            if (PaymentTypePicker.SelectedIndex == 0)
            {
                double pow = Math.Pow(1 + monthlyRate, months);
                double annuity = monthlyRate * pow / (pow - 1);
                double monthly = sum * annuity;

                MonthlyLabel.Text = $"Ежемесячный платеж: {monthly:F2} руб.";
                total = monthly * months;
            }
            // Дифференцированный платеж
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
        }

        private void ClearResults()
        {
            MonthlyLabel.Text = "Ежемесячный платеж: ";
            TotalLabel.Text = "Общая сумма: ";
            OverpayLabel.Text = "Переплата: ";
        }
    }
}