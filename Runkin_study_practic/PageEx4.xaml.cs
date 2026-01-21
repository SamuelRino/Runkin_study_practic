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
    /// Логика взаимодействия для PageEx4.xaml
    /// </summary>
    public partial class PageEx4 : Page
    {
        private Random rnd;
        private int[,] matr;
        public PageEx4()
        {
            InitializeComponent();

            rnd = new Random();

            matr = new int[5,5];

            for (int i = 0; i < matr.GetLength(0); i++)
            {
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    matr[i, j] = rnd.Next(20);
                }
            }

            Refresh();
        }

        private void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            Practic.FourthTask(ref matr);
            Refresh();
        }

        private void Refresh()
        {
            dgInput.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
        }

        private void btnFill_Click(object sender, RoutedEventArgs e)
        {
            rnd = new Random();

            for (int i = 0; i < matr.GetLength(0); i++)
            {
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    matr[i, j] = rnd.Next(20);
                }
            }

            Refresh();
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Дана матрица А(N,M). \nСтроку, содержащий максимальный элемент, поменять местами со строкой, содержащей минимальный элемент.");
        }

        private void dgInput_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexColumn = e.Column.DisplayIndex;
            int indexRow = e.Row.GetIndex();
            int oldValue = matr[indexRow, indexColumn];
            try
            {
                matr[indexRow, indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);
            }
            catch
            {
                MessageBox.Show("Введите корректное целое число");
            }
        }
    }
}
