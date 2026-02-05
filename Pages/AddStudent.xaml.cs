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
    /// Логика взаимодействия для AddStudent.xaml
    /// </summary>
    public partial class AddStudent : Page
    {
        private Student _student = new Student();

        public AddStudent()
        {
            InitializeComponent();
            LoadStudyGroups();
            LoadFormStudies();
        }

        private void LoadStudyGroups()
        {
            var context = college_managmentEntities1.GetContext();
            var studyGroups = context.StudyGroup.ToList();
            cbStudyGroup.ItemsSource = studyGroups;
            cbStudyGroup.SelectedValuePath = "id_StudyGroup";
        }

        private void LoadFormStudies()
        {
            var context = college_managmentEntities1.GetContext();
            var formStudies = context.FormStudy.ToList();
            cbFormStudy.ItemsSource = formStudies;
            cbFormStudy.SelectedValuePath = "id_FormStudy";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpBornDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату рождения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbStudyGroup.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbFormStudy.SelectedItem == null)
            {
                MessageBox.Show("Выберите форму обучения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _student.last_name = txtLastName.Text;
                _student.first_name = txtFirstName.Text;
                _student.middle_name = txtMiddleName.Text;
                _student.born_date = dpBornDate.SelectedDate.Value;
                _student.id_StudyGroup = (long)cbStudyGroup.SelectedValue;
                _student.id_FormStudy = (long)cbFormStudy.SelectedValue;

                var context = college_managmentEntities1.GetContext();
                context.Student.Add(_student);
                context.SaveChanges();

                MessageBox.Show("Студент успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}