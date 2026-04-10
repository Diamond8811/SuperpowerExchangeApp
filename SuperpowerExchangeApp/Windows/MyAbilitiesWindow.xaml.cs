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
    /// Логика взаимодействия для MyAbilitiesWindow.xaml
    /// </summary>
    public partial class MyAbilitiesWindow : Window
    {
        public MyAbilitiesWindow()
        {
            InitializeComponent();
            LoadAbilities();
        }

        private void LoadAbilities()
        {
            var abilities = Conn.superpowerExchange.Abilities
                .Where(a => a.DonorUserId == Session.CurrentUser.Id)
                .Select(a => new AbilityDisplay
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    SideEffects = a.SideEffects,
                    DurationDays = a.DurationDays,
                    PricePerDay = a.PricePerDay,
                    IsActive = a.IsActive
                }).ToList();
            dgAbilities.ItemsSource = abilities;
        }

        private void btnEditAbility_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int abilityId = (int)btn.Tag;
            Abilities ability = Conn.superpowerExchange.Abilities.FirstOrDefault(a => a.Id == abilityId);
            if (ability != null)
            {
                EditAbilityWindow editWin = new EditAbilityWindow(ability);
                editWin.ShowDialog();
                LoadAbilities();
            }
        }

        private void btnDeleteAbility_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int abilityId = (int)btn.Tag;
            Abilities ability = Conn.superpowerExchange.Abilities.FirstOrDefault(a => a.Id == abilityId);
            if (ability == null) return;

            bool hasContracts = Conn.superpowerExchange.Contracts.Any(c => c.AbilityId == abilityId && (c.Status == "pending" || c.Status == "active"));
            if (hasContracts)
            {
                MessageBox.Show("Нельзя удалить способность, по которой есть активные или ожидающие контракты.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить способность \"" + ability.Name + "\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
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

        private void btnAddAbility_Click(object sender, RoutedEventArgs e)
        {
            Abilities newAbility = new Abilities();
            newAbility.DonorUserId = Session.CurrentUser.Id;
            newAbility.IsActive = true;
            newAbility.DurationDays = 1;
            newAbility.PricePerDay = 0;
            newAbility.Name = "Новая способность";
            newAbility.Description = "Описание";
            newAbility.SideEffects = "Нет";
            newAbility.CreatedAt = DateTime.Now;

            Conn.superpowerExchange.Abilities.Add(newAbility);
            Conn.superpowerExchange.SaveChanges();

            EditAbilityWindow editWin = new EditAbilityWindow(newAbility);
            editWin.ShowDialog();
            LoadAbilities();
        }
    }

    public class AbilityDisplay
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SideEffects { get; set; }
        public int DurationDays { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; }
    }
}
