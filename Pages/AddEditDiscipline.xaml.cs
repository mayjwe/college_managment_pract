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
    /// Логика взаимодействия для AddEditDiscipline.xaml
    /// </summary>
    public partial class AddEditDiscipline : Page
    {
        private Discipline _discipline = new Discipline();
        private bool _isEditing = false;

        public AddEditDiscipline(Discipline discipline = null)
        {
            InitializeComponent();

            if (discipline != null)
            {
                _discipline = discipline;
                _isEditing = true;
            }

            if (_isEditing)
            {
                LoadDisciplineData();
                btnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadDisciplineData()
        {
            txtCode.Text = _discipline.code;
            txtTitle.Text = _discipline.title;
            txtHours.Text = _discipline.hours_FGOS.ToString();
            txtSemester.Text = _discipline.semester.ToString();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Введите код дисциплины!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название дисциплины!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtHours.Text, out int hours) || hours <= 0)
            {
                MessageBox.Show("Введите корректное количество часов (положительное число)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtSemester.Text, out int semester) || semester <= 0)
            {
                MessageBox.Show("Введите корректный семестр (положительное число)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _discipline.code = txtCode.Text;
                _discipline.title = txtTitle.Text;
                _discipline.hours_FGOS = hours;
                _discipline.semester = semester;

                var context = college_managmentEntities1.GetContext();

                if (!_isEditing)
                {
                    context.Discipline.Add(_discipline);
                }
                else
                {
                    context.Entry(_discipline).State = System.Data.Entity.EntityState.Modified;
                }

                context.SaveChanges();

                MessageBox.Show("Дисциплина успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_discipline == null || !_isEditing)
                return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту дисциплину?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = college_managmentEntities1.GetContext();

                    var curricula = context.Curriculum.Where(c => c.id_Discipline == _discipline.id_Discipline).ToList();
                    if (curricula.Any())
                    {
                        MessageBox.Show("Невозможно удалить дисциплину, так как она включена в учебные планы!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var grades = context.Grade.Where(g => g.id_Discipline == _discipline.id_Discipline).ToList();
                    if (grades.Any())
                    {
                        MessageBox.Show("Невозможно удалить дисциплину, так как есть оценки по этой дисциплине!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var schedules = context.Schedule.Where(s => s.id_Discipline == _discipline.id_Discipline).ToList();
                    if (schedules.Any())
                    {
                        MessageBox.Show("Невозможно удалить дисциплину, так как она есть в расписании!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    context.Discipline.Remove(_discipline);
                    context.SaveChanges();

                    MessageBox.Show("Дисциплина успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}