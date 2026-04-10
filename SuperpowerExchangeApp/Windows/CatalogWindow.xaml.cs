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
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        public CatalogWindow()
        {
            InitializeComponent();
            LoadAbilities();
            ApplyRoleVisibility();
        }

        private void LoadAbilities()
        {
            pnlCards.Children.Clear();
            var abilities = Conn.superpowerExchange.Abilities.Where(a => a.IsActive == true).ToList();

            foreach (var ability in abilities)
            {
                Border card = CreateAbilityCard(ability);
                pnlCards.Children.Add(card);
            }
        }

        private Border CreateAbilityCard(Abilities ability)
        {
            Border border = new Border();
            border.Background = new SolidColorBrush(Color.FromRgb(28, 28, 28));
            border.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 255, 255));
            border.BorderThickness = new Thickness(1);
            border.CornerRadius = new CornerRadius(10);
            border.Width = 280;
            border.Height = 380;
            border.Margin = new Thickness(10);
            border.Cursor = System.Windows.Input.Cursors.Hand;

            StackPanel panel = new StackPanel();
            panel.Margin = new Thickness(10);

            TextBlock icon = new TextBlock();
            icon.Text = "⚡";
            icon.FontSize = 48;
            icon.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 255));
            icon.HorizontalAlignment = HorizontalAlignment.Center;
            icon.Margin = new Thickness(0, 10, 0, 5);
            panel.Children.Add(icon);

            TextBlock name = new TextBlock();
            name.Text = ability.Name;
            name.FontSize = 18;
            name.FontWeight = FontWeights.Bold;
            name.Foreground = Brushes.White;
            name.TextWrapping = TextWrapping.Wrap;
            name.HorizontalAlignment = HorizontalAlignment.Center;
            name.Margin = new Thickness(0, 5, 0, 5);
            panel.Children.Add(name);

            Users donor = Conn.superpowerExchange.Users.FirstOrDefault(u => u.Id == ability.DonorUserId);
            TextBlock donorInfo = new TextBlock();
            donorInfo.Text = "Донор: " + (donor != null ? donor.FullName : "Неизвестен");
            donorInfo.FontSize = 12;
            donorInfo.Foreground = Brushes.LightGray;
            donorInfo.Margin = new Thickness(0, 2, 0, 2);
            panel.Children.Add(donorInfo);

            TextBlock desc = new TextBlock();
            desc.Text = ability.Description.Length > 100 ? ability.Description.Substring(0, 100) + "..." : ability.Description;
            desc.FontSize = 12;
            desc.Foreground = Brushes.White;
            desc.TextWrapping = TextWrapping.Wrap;
            desc.Margin = new Thickness(0, 10, 0, 5);
            panel.Children.Add(desc);

            TextBlock side = new TextBlock();
            side.Text = "⚠️ " + (ability.SideEffects != null ? ability.SideEffects : "Отсутствуют");
            side.FontSize = 11;
            side.Foreground = Brushes.Orange;
            side.TextWrapping = TextWrapping.Wrap;
            side.Margin = new Thickness(0, 5, 0, 5);
            panel.Children.Add(side);

            TextBlock price = new TextBlock();
            price.Text = string.Format("💰 {0:C} / день", ability.PricePerDay);
            price.FontSize = 14;
            price.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 255));
            price.FontWeight = FontWeights.Bold;
            price.Margin = new Thickness(0, 5, 0, 10);
            panel.Children.Add(price);

            Button actionButton = new Button();
            actionButton.Content = GetActionButtonText();
            actionButton.Tag = ability;
            actionButton.Click += ActionButton_Click;
            actionButton.HorizontalAlignment = HorizontalAlignment.Center;
            actionButton.Width = 150;
            panel.Children.Add(actionButton);

            if (Session.CurrentUser.RoleId == 1) 
            {
                StackPanel adminPanel = new StackPanel();
                adminPanel.Orientation = Orientation.Horizontal;
                adminPanel.HorizontalAlignment = HorizontalAlignment.Center;

                Button editBtn = new Button();
                editBtn.Content = "✏️";
                editBtn.Width = 40;
                editBtn.Margin = new Thickness(2);
                editBtn.Tag = ability;
                editBtn.Click += EditAbility_Click;

                Button deleteBtn = new Button();
                deleteBtn.Content = "🗑️";
                deleteBtn.Width = 40;
                deleteBtn.Margin = new Thickness(2);
                deleteBtn.Tag = ability;
                deleteBtn.Click += DeleteAbility_Click;

                adminPanel.Children.Add(editBtn);
                adminPanel.Children.Add(deleteBtn);
                panel.Children.Add(adminPanel);
            }

            border.Child = panel;
            return border;
        }

        private string GetActionButtonText()
        {
            if (Session.CurrentUser.RoleId == 1) return "Управление";
            if (Session.CurrentUser.RoleId == 3) return "Просмотр";
            return "Арендовать";
        }

        private void ActionButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Abilities ability = btn.Tag as Abilities;

            if (Session.CurrentUser.RoleId == 2) 
            {
                CreateContractWindow contractWindow = new CreateContractWindow(ability);
                contractWindow.ShowDialog();
                LoadAbilities();
            }
            else if (Session.CurrentUser.RoleId == 1)
            {
                EditAbilityWindow editWin = new EditAbilityWindow(ability);
                editWin.ShowDialog();
                LoadAbilities();
            }
            else if (Session.CurrentUser.RoleId == 3)
            {
                MessageBox.Show("Брокер может управлять контрактами через специальную панель.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditAbility_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Abilities ability = btn.Tag as Abilities;
            EditAbilityWindow editWin = new EditAbilityWindow(ability);
            editWin.ShowDialog();
            LoadAbilities();
        }

        private void DeleteAbility_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Abilities ability = btn.Tag as Abilities;
            if (MessageBox.Show("Удалить способность \"" + ability.Name + "\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    bool hasActiveContracts = Conn.superpowerExchange.Contracts.Any(c => c.AbilityId == ability.Id && c.Status == "active");
                    if (hasActiveContracts)
                    {
                        MessageBox.Show("Нельзя удалить способность, по которой есть активные контракты.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    Conn.superpowerExchange.Abilities.Remove(ability);
                    Conn.superpowerExchange.SaveChanges();
                    LoadAbilities();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ApplyRoleVisibility()
        {
            int roleId = Session.CurrentUser.RoleId;
            btnMyContracts.Visibility = Visibility.Collapsed;
            btnMyAbilities.Visibility = Visibility.Collapsed;
            btnManageContracts.Visibility = Visibility.Collapsed;
            btnAdminPanel.Visibility = Visibility.Collapsed;

            if (roleId == 1) 
            {
                btnAdminPanel.Visibility = Visibility.Visible;
                btnMyAbilities.Visibility = Visibility.Visible;
            }
            else if (roleId == 2) // User
            {
                btnMyContracts.Visibility = Visibility.Visible;
                if (Session.CurrentUser.IsDonor == true)
                    btnMyAbilities.Visibility = Visibility.Visible;
            }
            else if (roleId == 3) 
            {
                btnManageContracts.Visibility = Visibility.Visible;
                btnMyContracts.Visibility = Visibility.Visible; 
            }
        }

        private void btnMyContracts_Click(object sender, RoutedEventArgs e)
        {
            MyContractsWindow myContracts = new MyContractsWindow();
            myContracts.ShowDialog();
        }

        private void btnMyAbilities_Click(object sender, RoutedEventArgs e)
        {
            MyAbilitiesWindow myAbilities = new MyAbilitiesWindow();
            myAbilities.ShowDialog();
            LoadAbilities(); 
        }

        private void btnManageContracts_Click(object sender, RoutedEventArgs e)
        {
            ManageContractsWindow brokerWin = new ManageContractsWindow();
            brokerWin.ShowDialog();
        }

        private void btnAdminPanel_Click(object sender, RoutedEventArgs e)
        {
            AdminPanelWindow adminWin = new AdminPanelWindow();
            adminWin.ShowDialog();
            LoadAbilities();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }

}
