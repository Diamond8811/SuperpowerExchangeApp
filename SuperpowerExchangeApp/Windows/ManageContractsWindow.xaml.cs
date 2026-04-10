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
    /// Логика взаимодействия для ManageContractsWindow.xaml
    /// </summary>
    public partial class ManageContractsWindow : Window
    {
        public ManageContractsWindow()
        {
            InitializeComponent();
            LoadContracts();
        }

        private void LoadContracts()
        {
            var pending = from c in Conn.superpowerExchange.Contracts
                          join a in Conn.superpowerExchange.Abilities on c.AbilityId equals a.Id
                          join r in Conn.superpowerExchange.Users on c.RenterUserId equals r.Id
                          where c.Status == "pending"
                          select new ContractView
                          {
                              Id = c.Id,
                              AbilityName = a.Name,
                              RenterName = r.FullName,
                              StartDate = c.StartDate,
                              EndDate = c.EndDate,
                              TotalPrice = c.TotalPrice
                          };
            dgPending.ItemsSource = pending.ToList();

            var active = from c in Conn.superpowerExchange.Contracts
                         join a in Conn.superpowerExchange.Abilities on c.AbilityId equals a.Id
                         join r in Conn.superpowerExchange.Users on c.RenterUserId equals r.Id
                         join b in Conn.superpowerExchange.Users on c.BrokerUserId equals b.Id into brokerJoin
                         from b in brokerJoin.DefaultIfEmpty()
                         where c.Status == "active"
                         select new ContractView
                         {
                             Id = c.Id,
                             AbilityName = a.Name,
                             RenterName = r.FullName,
                             StartDate = c.StartDate,
                             EndDate = c.EndDate,
                             TotalPrice = c.TotalPrice,
                             BrokerName = b != null ? b.FullName : "Не назначен"
                         };
            dgActive.ItemsSource = active.ToList();
        }

        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int contractId = (int)btn.Tag;
            Contracts contract = Conn.superpowerExchange.Contracts.FirstOrDefault(c => c.Id == contractId);
            if (contract == null) return;

            try
            {
                contract.Status = "active";
                contract.BrokerUserId = Session.CurrentUser.Id;
                Conn.superpowerExchange.SaveChanges();
                LoadContracts();
                MessageBox.Show("Контракт подтверждён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnReject_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int contractId = (int)btn.Tag;
            Contracts contract = Conn.superpowerExchange.Contracts.FirstOrDefault(c => c.Id == contractId);
            if (contract == null) return;

            if (MessageBox.Show("Отклонить контракт №" + contractId + "?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    contract.Status = "cancelled";
                    contract.BrokerUserId = Session.CurrentUser.Id;
                    Conn.superpowerExchange.SaveChanges();
                    LoadContracts();
                    MessageBox.Show("Контракт отклонён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    public class ContractView
    {
        public int Id { get; set; }
        public string AbilityName { get; set; }
        public string RenterName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string BrokerName { get; set; }
    }
}
