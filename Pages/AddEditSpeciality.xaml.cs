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
    /// Логика взаимодействия для AddEditSpeciality.xaml
    /// </summary>
    public partial class AddEditSpeciality : Page
    {
        private Specialty _specialty = new Specialty();
        private bool _isEditing = false;

        public AddEditSpeciality(Specialty specialty = null)
        {
            InitializeComponent();

            if (specialty != null)
            {
                _specialty = specialty;
                _isEditing = true;
            }

            LoadQualifications();

            if (_isEditing)
            {
                LoadSpecialityData();
                btnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadSpecialityData()
        {
            txtCode.Text = _specialty.code;
            txtTitle.Text = _specialty.title;
            txtPeriodStudy.Text = _specialty.period_study;
            cbQualification.SelectedValue = _specialty.id_Qualification;
        }

        private void LoadQualifications()
        {
            var context = college_managmentEntities1.GetContext();
            var qualifications = context.Qualification.ToList();
            cbQualification.ItemsSource = qualifications;
            cbQualification.SelectedValuePath = "id_Qualification";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Введите код специальности!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название специальности!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbQualification.SelectedItem == null)
            {
                MessageBox.Show("Выберите квалификацию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPeriodStudy.Text))
            {
                MessageBox.Show("Введите срок обучения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _specialty.code = txtCode.Text;
                _specialty.title = txtTitle.Text;
                _specialty.id_Qualification = (long)cbQualification.SelectedValue;
                _specialty.period_study = txtPeriodStudy.Text;

                var context = college_managmentEntities1.GetContext();

                if (!_isEditing)
                {
                    context.Specialty.Add(_specialty);
                }
                else
                {
                    context.Entry(_specialty).State = System.Data.Entity.EntityState.Modified;
                }

                context.SaveChanges();

                MessageBox.Show("Специальность успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_specialty == null || !_isEditing)
                return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту специальность?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = college_managmentEntities1.GetContext();

                    var groups = context.StudyGroup.Where(g => g.id_Specialty == _specialty.id_Specialty).ToList();
                    if (groups.Any())
                    {
                        MessageBox.Show("Невозможно удалить специальность, так как к ней привязаны учебные группы!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var curricula = context.Curriculum.Where(c => c.id_Specialty == _specialty.id_Specialty).ToList();
                    if (curricula.Any())
                    {
                        MessageBox.Show("Невозможно удалить специальность, так как к ней привязаны учебные планы!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    context.Specialty.Remove(_specialty);
                    context.SaveChanges();

                    MessageBox.Show("Специальность успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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