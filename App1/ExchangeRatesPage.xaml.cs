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
    public partial class ExchangeRatesPage : ContentPage
    {
        public ExchangeRatesPage()
        {
            InitializeComponent();
            //DatePicker уже инициализирован в XAML (Date="05/29/2023")
        }
    }
}