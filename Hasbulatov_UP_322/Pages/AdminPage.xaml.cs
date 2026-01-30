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

namespace Hasbulatov_UP_322.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
        }

        private void SpisokButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.SpisokPage());
        }

        private void DebtButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.DebtPage());
        }

        private void OtchetButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.OtchetPage());
        }

        private void DebtReportButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.OtchetDebtPage());
        }
    }
}
