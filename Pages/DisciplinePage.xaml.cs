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
    /// Логика взаимодействия для DisciplinePage.xaml
    /// </summary>
    public partial class DisciplinePage : Page
    {
        public DisciplinePage()
        {
            InitializeComponent();
            LoadDisciplines();
            DataContext = this;
        }

        private void LoadDisciplines()
        {
            try
            {
                var context = college_managmentEntities1.GetContext();
                var disciplines = context.Discipline.ToList();
                ListViewRequest.ItemsSource = disciplines;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddPartner_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditDiscipline());
        }

        private void ListViewRequest_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListViewRequest.SelectedItem is Discipline selectedDiscipline)
            {
                var context = college_managmentEntities1.GetContext();
                var discipline = context.Discipline.FirstOrDefault(d => d.id_Discipline == selectedDiscipline.id_Discipline);

                if (discipline != null)
                {
                    NavigationService.Navigate(new AddEditDiscipline(discipline));
                }
                else
                {
                    MessageBox.Show($"Дисциплина не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = college_managmentEntities1.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ListViewRequest.ItemsSource = context.Discipline.ToList();
            }
        }
    }
}