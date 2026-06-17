using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App1
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CalculatorPage : ContentPage
    {
        public CalculatorPage()
        {
            InitializeComponent();
            PaymentTypePicker.SelectedIndex = 0;
        }
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            // 1. Получаем данные
            if (!double.TryParse(AmountEntry.Text, out double amount) || amount <= 0)
            {
                DisplayAlert("Ошибка", "Введите корректную сумму кредита", "OK");
                return;
            }

            int term = (int)TermSlider.Value;
            double annualRate = 5.0; // 5% как в примере
            double monthlyRate = annualRate / 12 / 100; // Месячная ставка в долях

            double totalAmount = 0;
            double overpayment = 0;
            double monthlyPayment = 0;

            // 2. Логика расчета
            if (PaymentTypePicker.SelectedIndex == 0) // Аннуитетный платеж
            {
                // Формула аннуитета: A = P * (r * (1 + r)^n) / ((1 + r)^n - 1)
                monthlyPayment = amount * (monthlyRate * Math.Pow(1 + monthlyRate, term)) / (Math.Pow(1 + monthlyRate, term) - 1);
                totalAmount = monthlyPayment * term;
                overpayment = totalAmount - amount;
                // Выводим ежемесячный платеж ТОЛЬКО для аннуитетного вида
                MonthlyPaymentLabel.IsVisible = true;
                MonthlyPaymentLabel.Text = $"Ежемесячный платеж: {monthlyPayment:F2} ₽";
            }
            else // Дифференцированный платеж
            {
                // При дифференцированном платеже ежемесячный платеж меняется,
                // поэтому по ТЗ мы его НЕ выводим (IsVisible = false).
                MonthlyPaymentLabel.IsVisible = false;

                // Упрощенный расчет общей переплаты для дифференцированного платежа:
                // Overpayment = (Сумма * Ставка/12 * (Срок + 1)) / 2
                overpayment = (amount * monthlyRate * (term + 1)) / 2;
                totalAmount = amount + overpayment;
            }

            // 3. Вывод результатов
            TotalAmountLabel.Text = $"Общая сумма: {totalAmount:F2} ₽";
            OverpaymentLabel.Text = $"Переплата: {overpayment:F2} ₽";
        }
    }
}
