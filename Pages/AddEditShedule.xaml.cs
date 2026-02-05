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
    /// Логика взаимодействия для AddEditShedule.xaml
    /// </summary>
    public partial class AddEditShedule : Page
    {
        private Schedule _shedule = new Schedule();
        private bool _isEditing = false;
        private long _originalSheduleId = 0;

        public AddEditShedule(Schedule shedule = null)
        {
            InitializeComponent();

            LoadStudyGroups();
            LoadDisciplines();
            LoadTeachers();
            LoadClassrooms();
            LoadDayWeeks();

            if (shedule != null)
            {
                _shedule = shedule;
                _isEditing = true;
                _originalSheduleId = shedule.id_Schedule;
                LoadSheduleData();
            }
        }

        private void LoadSheduleData()
        {
            cbStudyGroup.SelectedValue = _shedule.id_StudyGroup;
            cbDiscipline.SelectedValue = _shedule.id_Discipline;
            cbTeacher.SelectedValue = _shedule.id_Teacher;
            cbClassroom.SelectedValue = _shedule.id_Classroom;
            cbDayWeek.SelectedValue = _shedule.id_DayWeek;
            txtTime.Text = _shedule.time_shedule;
        }

        private void LoadDayWeeks()
        {
            var context = college_managmentEntities1.GetContext();
            var dayWeeks = context.DayWeek.ToList();
            cbDayWeek.ItemsSource = dayWeeks;
            cbDayWeek.SelectedValuePath = "id_DayWeek";
        }

        private void LoadStudyGroups()
        {
            var context = college_managmentEntities1.GetContext();
            var studyGroups = context.StudyGroup.ToList();
            cbStudyGroup.ItemsSource = studyGroups;
            cbStudyGroup.SelectedValuePath = "id_StudyGroup";
        }

        private void LoadDisciplines()
        {
            var context = college_managmentEntities1.GetContext();
            var disciplines = context.Discipline.ToList();
            cbDiscipline.ItemsSource = disciplines;
            cbDiscipline.SelectedValuePath = "id_Discipline";
        }

        private void LoadTeachers()
        {
            var context = college_managmentEntities1.GetContext();
            var teachers = context.Teacher.ToList();
            cbTeacher.ItemsSource = teachers;
            cbTeacher.SelectedValuePath = "id_Teacher";
        }

        private void LoadClassrooms()
        {
            var context = college_managmentEntities1.GetContext();
            var classrooms = context.Classroom.ToList();
            cbClassroom.ItemsSource = classrooms;
            cbClassroom.SelectedValuePath = "id_Classroom";
        }

        private bool CheckSheduleConflicts()
        {
            if (cbDayWeek.SelectedItem == null)
                return false;

            string selectedTime = txtTime.Text.Trim();

            var context = college_managmentEntities1.GetContext();
            var allSchedules = context.Schedule.ToList();

            long selectedDayWeekId = (long)cbDayWeek.SelectedValue;

            var classroomConflict = allSchedules
                .Where(s => s.id_Classroom == (long)cbClassroom.SelectedValue &&
                           s.id_DayWeek == selectedDayWeekId &&
                           s.time_shedule == selectedTime &&
                           s.id_Schedule != _originalSheduleId)
                .FirstOrDefault();

            if (classroomConflict != null)
            {
                MessageBox.Show($"Аудитория уже занята в это время другой группой!", "Конфликт расписания",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }

            var teacherConflict = allSchedules
                .Where(s => s.id_Teacher == (long)cbTeacher.SelectedValue &&
                           s.id_DayWeek == selectedDayWeekId &&
                           s.time_shedule == selectedTime &&
                           s.id_Schedule != _originalSheduleId)
                .FirstOrDefault();

            if (teacherConflict != null)
            {
                MessageBox.Show($"Преподаватель уже ведет занятие в это время в другой аудитории!", "Конфликт расписания",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }

            var groupConflict = allSchedules
                .Where(s => s.id_StudyGroup == (long)cbStudyGroup.SelectedValue &&
                           s.id_DayWeek == selectedDayWeekId &&
                           s.time_shedule == selectedTime &&
                           s.id_Schedule != _originalSheduleId)
                .FirstOrDefault();

            if (groupConflict != null)
            {
                MessageBox.Show($"Группа уже имеет занятие в это время!", "Конфликт расписания",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }

            return false;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbStudyGroup.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbDiscipline.SelectedItem == null)
            {
                MessageBox.Show("Выберите дисциплину!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbTeacher.SelectedItem == null)
            {
                MessageBox.Show("Выберите преподавателя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbClassroom.SelectedItem == null)
            {
                MessageBox.Show("Выберите аудиторию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbDayWeek.SelectedItem == null)
            {
                MessageBox.Show("Выберите день недели!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTime.Text))
            {
                MessageBox.Show("Введите время занятия!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CheckSheduleConflicts())
            {
                return;
            }

            try
            {
                _shedule.id_StudyGroup = (long)cbStudyGroup.SelectedValue;
                _shedule.id_Discipline = (long)cbDiscipline.SelectedValue;
                _shedule.id_Teacher = (long)cbTeacher.SelectedValue;
                _shedule.id_Classroom = (long)cbClassroom.SelectedValue;
                _shedule.id_DayWeek = (long)cbDayWeek.SelectedValue;
                _shedule.time_shedule = txtTime.Text.Trim();

                var context = college_managmentEntities1.GetContext();

                if (!_isEditing)
                {
                    context.Schedule.Add(_shedule);
                }
                else
                {
                    context.Entry(_shedule).State = System.Data.Entity.EntityState.Modified;
                }

                context.SaveChanges();

                MessageBox.Show("Расписание успешно сохранено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}