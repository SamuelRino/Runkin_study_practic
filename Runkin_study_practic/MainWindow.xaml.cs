using ClassLib;
using System.Text;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NavigateToPage1(object sender, RoutedEventArgs e)
        {
            fMainFrame.Navigate(new PageEx1());
        }

        private void NavigateToPage2(object sender, RoutedEventArgs e)
        {
            fMainFrame.Navigate(new PageEx2());
        }

        private void NavigateToPage3(object sender, RoutedEventArgs e)
        {
            fMainFrame.Navigate(new PageEx3());
        }

        private void NavigateToPage4(object sender, RoutedEventArgs e)
        {
            fMainFrame.Navigate(new PageEx4());
        }

        private void btnEx1_Click(object sender, RoutedEventArgs e)
        {
            Page currentPage = fMainFrame.Content as Page;
            if (!(currentPage is PageEx1)) NavigateToPage1(null, null);
        }

        private void btnEx2_Click(object sender, RoutedEventArgs e)
        {
            Page currentPage = fMainFrame.Content as Page;
            if (!(currentPage is PageEx2)) NavigateToPage2(null, null);
        }

        private void btnEx3_Click(object sender, RoutedEventArgs e)
        {
            Page currentPage = fMainFrame.Content as Page;
            if (!(currentPage is PageEx3)) NavigateToPage3(null, null);
        }

        private void btnEx4_Click(object sender, RoutedEventArgs e)
        {
            Page currentPage = fMainFrame.Content as Page;
            if (!(currentPage is PageEx4)) NavigateToPage4(null, null);
        }
    }
}