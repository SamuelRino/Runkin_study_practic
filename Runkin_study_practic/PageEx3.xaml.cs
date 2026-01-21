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
using static System.Net.Mime.MediaTypeNames;

namespace Runkin_study_practic
{
    /// <summary>
    /// Логика взаимодействия для PageEx3.xaml
    /// </summary>
    public partial class PageEx3 : Page
    {
        private Random rnd;
        private int[] masInput;
        private int[] masOutput;
        public PageEx3()
        {
            InitializeComponent();
            
            rnd = new Random();

            masInput = new int[10];

            masOutput = new int[10];

            for (int i = 0; i < masInput.Length; i++)
            {
                masInput[i] = rnd.Next(50);
            }

            Refresh();
        }

        private void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            int max = Practic.ThirdTask(masInput, out masOutput);
            tbOutputMax.Text = max.ToString();
            Refresh();
        }

        private void Refresh()
        {
            dgInput.ItemsSource = VisualArray.ToDataTable(masInput).DefaultView;
            dgOutput.ItemsSource = VisualArray.ToDataTable(masOutput).DefaultView;
        }

        private void btnFill_Click(object sender, RoutedEventArgs e)
        {
            rnd = new Random();

            masOutput = new int[10];

            tbOutputMax.Text = null;

            for (int i = 0; i < masInput.Length; i++)
            {
                masInput[i] = rnd.Next(50);
            }

            Refresh();
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Дан массив. \nТребуется найти максимальное значение элементов массива и отклонение от максимального для каждого из чисел.");
        }

        private void dgInput_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexColumn = e.Column.DisplayIndex;
            int indexRow = e.Row.GetIndex();
            int oldValue = masInput[indexColumn];
            try
            {
                masInput[indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);               
            }
            catch
            {
                MessageBox.Show("Введите корректное целое число");
            }
        }
    }
}
