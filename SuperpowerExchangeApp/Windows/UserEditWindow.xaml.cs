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
    /// Логика взаимодействия для UserEditWindow.xaml
    /// </summary>
    public partial class UserEditWindow : Window
    {
        private int _userId;

        public UserEditWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadRoles();
            LoadUserData();
        }

        private void LoadRoles()
        {
            var roles = Conn.superpowerExchange.Roles.ToList();
            cmbRole.ItemsSource = roles;
            cmbRole.SelectedValuePath = "Id";
            cmbRole.DisplayMemberPath = "Name";
        }

        private void LoadUserData()
        {
            Users user = Conn.superpowerExchange.Users.FirstOrDefault(u => u.Id == _userId);
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
                return;
            }
            txtUsername.Text = user.Username;
            txtEmail.Text = user.Email;
            txtFullName.Text = user.FullName;
            txtPhone.Text = user.ContactPhone;
            cmbRole.SelectedValue = user.RoleId;
            chkIsDonor.IsChecked = user.IsDonor;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Users user = Conn.superpowerExchange.Users.FirstOrDefault(u => u.Id == _userId);
                if (user == null) return;

                user.Email = txtEmail.Text.Trim();
                user.FullName = txtFullName.Text.Trim();
                user.ContactPhone = txtPhone.Text.Trim();
                user.RoleId = (int)cmbRole.SelectedValue;
                user.IsDonor = chkIsDonor.IsChecked == true;

                Conn.superpowerExchange.SaveChanges();
                MessageBox.Show("Данные обновлены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
