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
    /// Логика взаимодействия для HistoryPage.xaml
    /// </summary>
    public partial class HistoryPage : Page
    {
        public HistoryPage()
        {
            InitializeComponent();
            LoadHistory();
            DataContext = this;
        }

        private void LoadHistory()
        {
            try
            {
                var context = college_managmentEntities1.GetContext();
                var history = context.History
                    .Include("Student")
                    .Include("StatusStudent")
                    .Include("StudyGroup")
                    .ToList();
                ListViewRequest.ItemsSource = history;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddHistory_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddHistory());
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var context = college_managmentEntities1.GetContext();
            if (Visibility == Visibility.Visible)
            {
                context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ListViewRequest.ItemsSource = context.History
                    .Include("Student")
                    .Include("StatusStudent")
                    .Include("StudyGroup")
                    .ToList();
            }
        }
    }
}