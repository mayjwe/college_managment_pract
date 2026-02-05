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
    /// Логика взаимодействия для AddEditClassroom.xaml
    /// </summary>
    public partial class AddEditClassroom : Page
    {
        private Classroom _classroom = new Classroom();
        private bool _isEditing = false;

        public AddEditClassroom(Classroom classroom = null)
        {
            InitializeComponent();

            if (classroom != null)
            {
                _classroom = classroom;
                _isEditing = true;
            }

            LoadTypeClassrooms();
            LoadEquipments();

            if (_isEditing)
            {
                LoadClassroomData();
                btnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadClassroomData()
        {
            txtNumber.Text = _classroom.number.ToString();
            txtQuantityMax.Text = _classroom.quantity_max.ToString();
            cbTypeClassroom.SelectedValue = _classroom.id_TypeClassroom;
            cbEquipment.SelectedValue = _classroom.id_Equipment;
        }

        private void LoadTypeClassrooms()
        {
            var context = college_managmentEntities1.GetContext();
            var typeClassrooms = context.TypeClassroom.ToList();
            cbTypeClassroom.ItemsSource = typeClassrooms;
            cbTypeClassroom.SelectedValuePath = "id_TypeClassroom";
        }

        private void LoadEquipments()
        {
            var context = college_managmentEntities1.GetContext();
            var equipments = context.Equipment.ToList();
            cbEquipment.ItemsSource = equipments;
            cbEquipment.SelectedValuePath = "id_Equipment";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtNumber.Text, out int number) || number <= 0)
            {
                MessageBox.Show("Введите корректный номер аудитории (положительное число)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtQuantityMax.Text, out int quantityMax) || quantityMax <= 0)
            {
                MessageBox.Show("Введите корректную вместимость (положительное число)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbTypeClassroom.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип аудитории!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _classroom.number = number;
                _classroom.quantity_max = quantityMax;
                _classroom.id_TypeClassroom = (long)cbTypeClassroom.SelectedValue;

                if (cbEquipment.SelectedItem != null)
                {
                    _classroom.id_Equipment = (long?)cbEquipment.SelectedValue;
                }
                else
                {
                    _classroom.id_Equipment = null;
                }

                var context = college_managmentEntities1.GetContext();

                if (!_isEditing)
                {
                    context.Classroom.Add(_classroom);
                }
                else
                {
                    context.Entry(_classroom).State = System.Data.Entity.EntityState.Modified;
                }

                context.SaveChanges();

                MessageBox.Show("Аудитория успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_classroom == null || !_isEditing)
                return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту аудиторию?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = college_managmentEntities1.GetContext();

                    var schedules = context.Schedule.Where(s => s.id_Classroom == _classroom.id_Classroom).ToList();
                    if (schedules.Any())
                    {
                        MessageBox.Show("Невозможно удалить аудиторию, так как она используется в расписании!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    context.Classroom.Remove(_classroom);
                    context.SaveChanges();

                    MessageBox.Show("Аудитория успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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