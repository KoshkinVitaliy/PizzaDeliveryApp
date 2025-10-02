using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PizzaDeliveryApp.View
{
    /// <summary>
    /// Логика взаимодействия для MenuWindow.xaml
    /// </summary>
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
            LoadSalads();
        }

        private void LoadSalads()
        {
            List<string> salads = new List<string>();

            salads.Add("Цезарь, 300 гр.");
            salads.Add("Оливье, 350 гр.");
            salads.Add("Айсберг, 280 гр.");
            salads.Add("Винегрет, 300 гр.");
            salads.Add("Грузинский, 300 гр.");
            salads.Add("Сельдь под шубой, 380 гр.");
            salads.Add("Витаминный, 320 гр.");
            salads.Add("Глухарь, 400 гр.");

            SaladsListBox.ItemsSource = salads;
        }
    }
}
