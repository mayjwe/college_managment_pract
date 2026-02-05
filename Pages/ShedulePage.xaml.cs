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
    /// Логика взаимодействия для ShedulePage.xaml
    /// </summary>
    public partial class ShedulePage : Page
    {
        public ShedulePage()
        {
            InitializeComponent();
            LoadShedules();
            DataContext = this;
        }

        private void LoadShedules()
        {
            try
            {
                var context = college_managmentEntities1.GetContext();
                var shedules = context.Schedule
                    .Include("StudyGroup")
                    .Include("Discipline")
                    .Include("Teacher")
                    .Include("Classroom")
                    .Include("DayWeek")
                    .ToList();
                ListViewRequest.ItemsSource = shedules;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddEditSchedule_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditShedule());
        }

        private void ListViewRequest_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListViewRequest.SelectedItem is Schedule selectedShedule)
            {
                var context = college_managmentEntities1.GetContext();
                var shedule = context.Schedule.FirstOrDefault(s => s.id_Schedule == selectedShedule.id_Schedule);

                if (shedule != null)
                {
                    NavigationService.Navigate(new AddEditShedule(shedule));
                }
                else
                {
                    MessageBox.Show($"Расписание не найдено", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = college_managmentEntities1.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ListViewRequest.ItemsSource = context.Schedule
                    .Include("StudyGroup")
                    .Include("Discipline")
                    .Include("Teacher")
                    .Include("Classroom")
                    .Include("DayWeek")
                    .ToList();
            }
        }
    }
}