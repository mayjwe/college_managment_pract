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
using college_managment_pract.Pages;

namespace college_managment_pract
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FrmMain.Navigate(new SpecialityPage());
            UpdateNavigationButtons(true);
        }

        private void FrmMain_ContentRendered(object sender, System.EventArgs e)
        {
            var isListPage = FrmMain.Content is SpecialityPage ||
                            FrmMain.Content is DisciplinePage ||
                            FrmMain.Content is ClassroomPage ||
                            FrmMain.Content is ShedulePage ||
                            FrmMain.Content is StudentPage ||
                            FrmMain.Content is HistoryPage;

            UpdateNavigationButtons(isListPage);
        }

        public void UpdateNavigationButtons(bool isListPage)
        {
            if (isListPage)
            {
                NavButtonsPanel.Visibility = Visibility.Visible;
                btnBack.Visibility = Visibility.Hidden;
            }
            else
            {
                NavButtonsPanel.Visibility = Visibility.Hidden;
                btnBack.Visibility = Visibility.Visible;
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (FrmMain.CanGoBack)
            {
                FrmMain.GoBack();
                UpdateNavigationButtons(true);
            }
        }

        private void btnSpeciality_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new SpecialityPage());
            UpdateNavigationButtons(true);
        }

        private void btnDiscipline_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new DisciplinePage());
            UpdateNavigationButtons(true);
        }

        private void btnClassroom_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new ClassroomPage());
            UpdateNavigationButtons(true);
        }

        private void btnShedule_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new ShedulePage());
            UpdateNavigationButtons(true);
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new HistoryPage());
            UpdateNavigationButtons(true);
        }

        private void btnStudent_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new StudentPage());
            UpdateNavigationButtons(true);
        }
    }
}