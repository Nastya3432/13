using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace StudentDiary
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<GradeRecord> allGrades = new ObservableCollection<GradeRecord>();
        private ObservableCollection<GradeRecord> filteredGrades = new ObservableCollection<GradeRecord>();

        public MainWindow()
        {
            InitializeComponent();
            LoadSampleData();
            ApplyFilter();

            this.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
                    AddGrade();
                else if (e.Key == Key.E && Keyboard.Modifiers == ModifierKeys.Control)
                    EditGrade();
                else if (e.Key == Key.Delete)
                    DeleteGrade();
            };
        }

        private void LoadSampleData()
        {
            allGrades.Add(new GradeRecord { Subject = "Математика", Date = DateTime.Today, Grade = "5" });
            allGrades.Add(new GradeRecord { Subject = "Физика", Date = DateTime.Today.AddDays(-2), Grade = "4" });
            allGrades.Add(new GradeRecord { Subject = "Программирование", Date = DateTime.Today, Grade = "5" });
            allGrades.Add(new GradeRecord { Subject = "Русский язык", Date = DateTime.Today.AddDays(-1), Grade = "4" });
            allGrades.Add(new GradeRecord { Subject = "Английский язык", Date = DateTime.Today.AddDays(-3), Grade = "3" });
        }

        private void ApplyFilter()
        {
            filteredGrades.Clear();
            var selectedDate = FilterDatePicker.SelectedDate;
            var query = allGrades.AsEnumerable();

            if (selectedDate.HasValue)
                query = query.Where(g => g.Date.Date == selectedDate.Value.Date);

            foreach (var item in query.OrderByDescending(g => g.Date))
                filteredGrades.Add(item);

            GradesDataGrid.ItemsSource = filteredGrades;
        }

        private void AddGrade()
        {
            if (string.IsNullOrWhiteSpace(NewSubjectTextBox.Text))
            {
                MessageBox.Show("Введите предмет!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NewGradeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите оценку!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedGrade = (NewGradeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString();

            allGrades.Add(new GradeRecord
            {
                Subject = NewSubjectTextBox.Text.Trim(),
                Date = NewDatePicker.SelectedDate ?? DateTime.Today,
                Grade = selectedGrade
            });

            ApplyFilter();

            NewSubjectTextBox.Text = "";
            NewGradeComboBox.SelectedIndex = -1;

            MessageBox.Show("Оценка добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditGrade()
        {
            var selected = GradesDataGrid.SelectedItem as GradeRecord;
            if (selected == null)
            {
                MessageBox.Show("Выберите оценку!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewSubjectTextBox.Text = selected.Subject;
            NewDatePicker.SelectedDate = selected.Date;

            foreach (System.Windows.Controls.ComboBoxItem item in NewGradeComboBox.Items)
            {
                if (item.Content.ToString() == selected.Grade)
                {
                    NewGradeComboBox.SelectedItem = item;
                    break;
                }
            }

            allGrades.Remove(selected);

            if (string.IsNullOrWhiteSpace(NewSubjectTextBox.Text))
                return;

            if (NewGradeComboBox.SelectedItem == null)
                return;

            string newGrade = (NewGradeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString();

            allGrades.Add(new GradeRecord
            {
                Subject = NewSubjectTextBox.Text.Trim(),
                Date = NewDatePicker.SelectedDate ?? DateTime.Today,
                Grade = newGrade
            });

            ApplyFilter();

            NewSubjectTextBox.Text = "";
            NewGradeComboBox.SelectedIndex = -1;

            MessageBox.Show("Оценка отредактирована!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteGrade()
        {
            var selected = GradesDataGrid.SelectedItem as GradeRecord;
            if (selected == null)
            {
                MessageBox.Show("Выберите оценку!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить оценку по предмету {selected.Subject}?",
                                       "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                allGrades.Remove(selected);
                ApplyFilter();
                MessageBox.Show("Оценка удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            FilterDatePicker.SelectedDate = null;
            ApplyFilter();
        }

        private void AddGradeButton_Click(object sender, RoutedEventArgs e)
        {
            AddGrade();
        }

        private void AddGradeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddGrade();
        }

        private void EditGradeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            EditGrade();
        }

        private void DeleteGradeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            DeleteGrade();
        }

        private void ShowAllMenuItem_Click(object sender, RoutedEventArgs e)
        {
            FilterDatePicker.SelectedDate = null;
            ApplyFilter();
        }

        private void ResetFilterMenuItem_Click(object sender, RoutedEventArgs e)
        {
            FilterDatePicker.SelectedDate = null;
            ApplyFilter();
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из программы?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        }

        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Электронный дневник студента\nВерсия 1.0", "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class GradeRecord
    {
        public string Subject { get; set; }
        public DateTime Date { get; set; }
        public string Grade { get; set; }
    }
}