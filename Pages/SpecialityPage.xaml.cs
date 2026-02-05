using college_managment_pract.Model;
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

namespace college_managment_pract.Pages
{
    /// <summary>
    /// Логика взаимодействия для SpecialityPage.xaml
    /// </summary>
    public partial class SpecialityPage : Page
    {
        public SpecialityPage()
        {
            InitializeComponent();
            LoadSpecialities();
            DataContext = this;
        }

        private void LoadSpecialities()
        {
            try
            {
                var context = college_managmentEntities1.GetContext();
                var specialities = context.Specialty.Include("Qualification").ToList();
                ListViewRequest.ItemsSource = specialities;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddPartner_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditSpeciality());
        }

        private void ListViewRequest_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListViewRequest.SelectedItem is Specialty selectedSpecialty)
            {
                var context = college_managmentEntities1.GetContext();
                var specialty = context.Specialty.FirstOrDefault(s => s.id_Specialty == selectedSpecialty.id_Specialty);

                if (specialty != null)
                {
                    NavigationService.Navigate(new AddEditSpeciality(specialty));
                }
                else
                {
                    MessageBox.Show($"Специальность не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = college_managmentEntities1.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ListViewRequest.ItemsSource = context.Specialty.Include("Qualification").ToList();
            }
        }
    }
}