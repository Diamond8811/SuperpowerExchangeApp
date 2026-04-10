using SuperpowerExchangeApp.Connections;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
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

namespace SuperpowerExchangeApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для MyContractsWindow.xaml
    /// </summary>
    public partial class MyContractsWindow : Window
    {
        public MyContractsWindow()
        {
            InitializeComponent();
            LoadContracts();
        }

        private void LoadContracts()
        {
            int currentUserId = Session.CurrentUser.Id;
            var contracts = (from c in Conn.superpowerExchange.Contracts
                             join a in Conn.superpowerExchange.Abilities on c.AbilityId equals a.Id
                             join d in Conn.superpowerExchange.Users on a.DonorUserId equals d.Id
                             where c.RenterUserId == currentUserId || a.DonorUserId == currentUserId
                             select new ContractDisplay
                             {
                                 Id = c.Id,
                                 AbilityName = a.Name,
                                 DonorName = d.FullName,
                                 StartDate = c.StartDate,
                                 EndDate = c.EndDate,
                                 TotalPrice = c.TotalPrice,
                                 Status = c.Status,
                                 CancelVisible = (c.Status == "pending" || c.Status == "active") ? "Visible" : "Collapsed"
                             }).ToList();

            dgContracts.ItemsSource = contracts;
        }

        private void btnCancelContract_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int contractId = (int)btn.Tag;
            Contracts contract = Conn.superpowerExchange.Contracts.FirstOrDefault(c => c.Id == contractId);
            if (contract == null) return;

            if (MessageBox.Show("Отменить контракт №" + contractId + "?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    contract.Status = "cancelled";
                    Conn.superpowerExchange.SaveChanges();
                    LoadContracts();
                    MessageBox.Show("Контракт отменён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка отмены: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    public class ContractDisplay
    {
        public int Id { get; set; }
        public string AbilityName { get; set; }
        public string DonorName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public string CancelVisible { get; set; }
    }
}
