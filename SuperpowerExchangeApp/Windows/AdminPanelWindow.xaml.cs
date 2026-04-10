using SuperpowerExchangeApp.Connections;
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
using System.Windows.Shapes;

namespace SuperpowerExchangeApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для AdminPanelWindow.xaml
    /// </summary>
    public partial class AdminPanelWindow : Window
    {
        public AdminPanelWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = from u in Conn.superpowerExchange.Users
                        join r in Conn.superpowerExchange.Roles on u.RoleId equals r.Id
                        select new UserDisplay
                        {
                            Id = u.Id,
                            Username = u.Username,
                            Email = u.Email,
                            FullName = u.FullName,
                            ContactPhone = u.ContactPhone,
                            RoleName = r.Name,
                            IsDonor = u.IsDonor
                        };
            dgUsers.ItemsSource = users.ToList();
        }

        private void btnEditUser_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int userId = (int)btn.Tag;
            UserEditWindow editWin = new UserEditWindow(userId);
            editWin.ShowDialog();
            LoadUsers();
        }

        private void btnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int userId = (int)btn.Tag;
            if (userId == Session.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить самого себя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить пользователя?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Users user = Conn.superpowerExchange.Users.FirstOrDefault(u => u.Id == userId);
                    if (user == null) return;

                    bool hasContracts = Conn.superpowerExchange.Contracts.Any(c => c.RenterUserId == userId || c.Abilities.DonorUserId == userId);
                    if (hasContracts)
                    {
                        MessageBox.Show("Невозможно удалить пользователя, связанного с контрактами.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Conn.superpowerExchange.Users.Remove(user);
                    Conn.superpowerExchange.SaveChanges();
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow reg = new RegisterWindow();
            reg.ShowDialog();
            LoadUsers();
        }
    }

    public class UserDisplay
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string ContactPhone { get; set; }
        public string RoleName { get; set; }
        public bool IsDonor { get; set; }
    }
}
