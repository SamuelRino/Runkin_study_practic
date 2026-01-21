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
    /// Логика взаимодействия для PageEx1.xaml
    /// </summary>
    public partial class PageEx1 : Page
    {
        public PageEx1()
        {
            InitializeComponent();
        }

        private void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            bool validate = int.TryParse(tbInput.Text, out int value);
            if (validate)
            {
                try
                {
                    bool task = Practic.FirstTask(value);
                    if (task)
                    {
                        MessageBox.Show("Число оканчивается на чётную цифру");
                    }
                    else
                    {
                        MessageBox.Show("Число оканчивается на нечётную цифру");
                    }
                }
                catch (ArgumentException)
                {
                    MessageBox.Show("Введите двухзначное число");
                }                
            }
            else
            {
                MessageBox.Show("Введите корректное значение");
            }
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ввести двузначное число. \nОпределить: оканчивается ли оно чётной цифрой.");
        }
    }
}
