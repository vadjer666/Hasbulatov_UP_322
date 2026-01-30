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
using System.Data.Entity;

namespace Hasbulatov_UP_322.Pages
{
    /// <summary>
    /// Логика взаимодействия для OtchetDebtPage.xaml
    /// </summary>
    public partial class OtchetDebtPage : Page
    {
        private Entities _context = new Entities();
        public OtchetDebtPage()
        {
            InitializeComponent();
            LoadReportData();
        }

        private void LoadReportData()
        {
            try
            {
                var allPayments = _context.OtchetPoOplates
                    .Include(o => o.Owner1)
                    .AsNoTracking()
                    .ToList();

                // Рассчитываем общие суммы
                decimal totalAccrued = allPayments.Sum(p => p.Accrued);
                decimal totalPaid = allPayments.Sum(p => p.Paid ?? 0);

                // Общая задолженность
                decimal totalDebt = totalAccrued - totalPaid;

                // Находим должников
                var debtors = allPayments
                    .Where(p => (p.Paid ?? 0) < p.Accrued)
                    .Select(p => new
                    {
                        Adress = p.Adress,
                        OwnerName = p.Owner1?.Name ?? "Не указан",
                        Apartment = p.Apartment,
                        Accrued = p.Accrued,
                        Paid = p.Paid ?? 0,
                        Debt = p.Accrued - (p.Paid ?? 0)
                    })
                    .Distinct()
                    .ToList();

                // Обновляем текстовые блоки с суммами
                TotalDebtText.Text = $"{totalDebt:N2} ₽";
                TotalPaidText.Text = $"{totalPaid:N2} ₽";
                DebtorsCountText.Text = debtors.Count.ToString();

                // Заполняем список должников
                DebtorsListView.ItemsSource = debtors
                    .Select(d => new
                    {
                        d.Adress,
                        d.OwnerName
                    })
                    .OrderBy(d => d.Adress)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных отчета: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
