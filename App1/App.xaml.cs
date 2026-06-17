using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new TabbedPage
            {
                Children =
                {
                    new CalculatorPage { Title = "Кредитный калькулятор", IconImageSource = "calculator.png" },
                    new ExchangeRatesPage { Title = "Курсы валют", IconImageSource = "currency.png" }
                }
            };
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
