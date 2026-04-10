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
    /// Логика взаимодействия для CreateContractWindow.xaml
    /// </summary>
    public partial class CreateContractWindow : Window
    {
        private Abilities _ability;

        public CreateContractWindow(Abilities ability)
        {
            InitializeComponent();
            _ability = ability;
            LoadAbilityInfo();
            dpStart.SelectedDateChanged += OnDateChanged;
            dpEnd.SelectedDateChanged += OnDateChanged;
        }

        private void LoadAbilityInfo()
        {
            txtAbilityName.Text = _ability.Name;
            Users donor = Conn.superpowerExchange.Users.FirstOrDefault(u => u.Id == _ability.DonorUserId);
            txtDonorName.Text = donor != null ? donor.FullName : "Неизвестен";
            txtPricePerDay.Text = string.Format("{0:C}", _ability.PricePerDay);
            dpStart.SelectedDate = DateTime.Now.AddDays(1);
            dpEnd.SelectedDate = DateTime.Now.AddDays(1);
            CalculateTotal();
        }

        private void OnDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (dpStart.SelectedDate == null || dpEnd.SelectedDate == null)
            {
                txtTotal.Text = "0";
                return;
            }
            DateTime start = dpStart.SelectedDate.Value;
            DateTime end = dpEnd.SelectedDate.Value;
            if (end < start)
            {
                txtTotal.Text = "Ошибка: дата окончания раньше начала";
                return;
            }
            int days = (end - start).Days + 1;
            decimal total = _ability.PricePerDay * days;
            txtTotal.Text = string.Format("{0:C}", total);
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (dpStart.SelectedDate == null || dpEnd.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты аренды.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime start = dpStart.SelectedDate.Value;
            DateTime end = dpEnd.SelectedDate.Value;
            if (end < start)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int days = (end - start).Days + 1;
            decimal total = _ability.PricePerDay * days;

            try
            {
                Contracts contract = new Contracts();
                contract.AbilityId = _ability.Id;
                contract.RenterUserId = Session.CurrentUser.Id;
                contract.BrokerUserId = null;
                contract.StartDate = start;
                contract.EndDate = end;
                contract.TotalPrice = total;
                contract.Status = "pending";
                contract.CreatedAt = DateTime.Now;

                Conn.superpowerExchange.Contracts.Add(contract);
                Conn.superpowerExchange.SaveChanges();

                MessageBox.Show("Заявка на аренду создана и ожидает подтверждения брокера.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании контракта: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}