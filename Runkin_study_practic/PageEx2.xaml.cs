using ClassLib;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Runkin_study_practic
{
    /// <summary>
    /// Логика взаимодействия для PageEx2.xaml
    /// </summary>
    public partial class PageEx2 : Page
    {
        public PageEx2()
        {
            InitializeComponent();
        }

        private void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            bool validate1 = int.TryParse(tbInput1.Text, out int value1);
            bool validate2 = int.TryParse(tbInput2.Text, out int value2);
            bool validate3 = int.TryParse(tbInput3.Text, out int value3);

            if (!string.IsNullOrWhiteSpace(tbInput1.Text) && !string.IsNullOrWhiteSpace(tbInput2.Text) && !string.IsNullOrWhiteSpace(tbInput3.Text))
            {
                if (validate1 && validate2 && validate3)
                {
                    int sum = Practic.SecondTask(value1, value2, value3);

                    tbOutput.Text = sum.ToString();
                }
                else
                {
                    MessageBox.Show("Введите корректные значения");
                }
            }
            else MessageBox.Show("Заполните все поля");
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ввести три целых числа. \nНайти сумму тех чисел, которые больше пяти.");
        }
    }
}
