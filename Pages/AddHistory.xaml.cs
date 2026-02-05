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
    /// Логика взаимодействия для AddHistory.xaml
    /// </summary>
    public partial class AddHistory : Page
    {
        private History _history = new History();

        public AddHistory()
        {
            InitializeComponent();

            LoadStudents();
            LoadStatusStudents();
            LoadStudyGroups();
        }

        private void LoadStudents()
        {
            var context = college_managmentEntities1.GetContext();
            var students = context.Student.ToList();
            cbStudent.ItemsSource = students;
            cbStudent.SelectedValuePath = "id_Student";
            cbStudent.DisplayMemberPath = "last_name";
        }

        private void LoadStatusStudents()
        {
            var context = college_managmentEntities1.GetContext();
            var statuses = context.StatusStudent.ToList();
            cbStatusStudent.ItemsSource = statuses;
            cbStatusStudent.SelectedValuePath = "id_StatusStudent";
        }

        private void LoadStudyGroups()
        {
            var context = college_managmentEntities1.GetContext();
            var studyGroups = context.StudyGroup.ToList();
            cbStudyGroup.ItemsSource = studyGroups;
            cbStudyGroup.SelectedValuePath = "id_StudyGroup";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbStudent.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbStatusStudent.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _history.id_Student = (long)cbStudent.SelectedValue;
                _history.id_StatusStudent = (long)cbStatusStudent.SelectedValue;

                if (cbStudyGroup.SelectedItem != null)
                {
                    _history.id_StudyGroup = (long?)cbStudyGroup.SelectedValue;
                }
                else
                {
                    _history.id_StudyGroup = null;
                }

                var context = college_managmentEntities1.GetContext();
                context.History.Add(_history);
                context.SaveChanges();

                MessageBox.Show("Запись в истории успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}