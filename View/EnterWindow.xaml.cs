using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для EnterWindow.xaml
    /// </summary>
    public partial class EnterWindow : Window
    {
        public EnterWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var name = NameTextBox.Text;
            var phone = PhoneTextBox.Text;

            if(name.Equals("") || phone.Equals(""))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!");
            }
            else
            {
                CheckNameAndPhone(name, phone);
            }
        }

        private void CheckNameAndPhone(string name, string phone)
        {
            if(!Regex.IsMatch(name, "^[а-яА-ЯёЁ]*$"))
            {
                MessageBox.Show("Некорректное имя!");
            }
            else
            {
                if (!Regex.IsMatch(phone, @"^\+7\d{10}$"))
                {
                    MessageBox.Show("Некорректный номер телефона!");
                }
                else
                {
                    MenuWindow menuWindow = new MenuWindow();
                    menuWindow.Show();
                    this.Close();
                }
            }
        }
    }
}
