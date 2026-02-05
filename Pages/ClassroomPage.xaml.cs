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
    /// Логика взаимодействия для ClassroomPage.xaml
    /// </summary>
    public partial class ClassroomPage : Page
    {
        public ClassroomPage()
        {
            InitializeComponent();
            LoadClassrooms();
            DataContext = this;
        }

        private void LoadClassrooms()
        {
            try
            {
                var context = college_managmentEntities1.GetContext();
                var classrooms = context.Classroom
                    .Include("TypeClassroom")
                    .Include("Equipment")
                    .ToList();
                ListViewRequest.ItemsSource = classrooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddPartner_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditClassroom());
        }

        private void ListViewRequest_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListViewRequest.SelectedItem is Classroom selectedClassroom)
            {
                var context = college_managmentEntities1.GetContext();
                var classroom = context.Classroom.FirstOrDefault(c => c.id_Classroom == selectedClassroom.id_Classroom);

                if (classroom != null)
                {
                    NavigationService.Navigate(new AddEditClassroom(classroom));
                }
                else
                {
                    MessageBox.Show($"Аудитория не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = college_managmentEntities1.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ListViewRequest.ItemsSource = context.Classroom
                    .Include("TypeClassroom")
                    .Include("Equipment")
                    .ToList();
            }
        }
    }
}