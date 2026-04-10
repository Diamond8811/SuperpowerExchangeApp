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
    /// Логика взаимодействия для EditAbilityWindow.xaml
    /// </summary>
    public partial class EditAbilityWindow : Window
    {
        private Abilities _ability;

        public EditAbilityWindow(Abilities ability)
        {
            InitializeComponent();
            _ability = ability;
            LoadAbilityData();
        }

        private void LoadAbilityData()
        {
            txtName.Text = _ability.Name;
            txtDescription.Text = _ability.Description;
            txtSideEffects.Text = _ability.SideEffects;
            txtDurationDays.Text = _ability.DurationDays.ToString();
            txtPricePerDay.Text = _ability.PricePerDay.ToString();
            chkIsActive.IsChecked = _ability.IsActive;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _ability.Name = txtName.Text.Trim();
                _ability.Description = txtDescription.Text.Trim();
                _ability.SideEffects = txtSideEffects.Text.Trim();

                int duration;
                if (!int.TryParse(txtDurationDays.Text.Trim(), out duration) || duration <= 0)
                {
                    MessageBox.Show("Введите корректное количество дней (целое число >0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _ability.DurationDays = duration;

                decimal price;
                if (!decimal.TryParse(txtPricePerDay.Text.Trim(), out price) || price < 0)
                {
                    MessageBox.Show("Введите корректную цену (число >=0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _ability.PricePerDay = price;

                _ability.IsActive = chkIsActive.IsChecked == true;

                Conn.superpowerExchange.SaveChanges();
                MessageBox.Show("Способность сохранена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
