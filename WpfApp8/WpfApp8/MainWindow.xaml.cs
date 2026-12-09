using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace WpfApp8
{
    public partial class MainWindow : Window
    {
        ObservableCollection<Workout> workouts = new ObservableCollection<Workout>();
        string fileName = "workouts.json";

        public MainWindow()
        {
            InitializeComponent();

            if (File.Exists(fileName))
            {
                string json = File.ReadAllText(fileName);
                List<Workout> list = JsonSerializer.Deserialize<List<Workout>>(json);
                foreach (Workout w in list)
                {
                    workouts.Add(w);
                }
            }

            lbWorkouts.ItemsSource = workouts;
            UpdateStatus();
        }

        void SaveToFile()
        {
            string json = JsonSerializer.Serialize(workouts);
            File.WriteAllText(fileName, json);
        }

        void UpdateStatus()
        {
            tbStatus.Text = "Записано тренировок: " + workouts.Count;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            WorkoutWindow window = new WorkoutWindow(null);
            if (window.ShowDialog() == true)
            {
                workouts.Add(window.Result);
                SaveToFile();
                UpdateStatus();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Workout selected = lbWorkouts.SelectedItem as Workout;
            if (selected == null)
            {
                MessageBox.Show("Выберите тренировку");
                return;
            }

            WorkoutWindow window = new WorkoutWindow(selected);
            if (window.ShowDialog() == true)
            {
                int index = workouts.IndexOf(selected);
                workouts[index] = window.Result;
                SaveToFile();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Workout selected = lbWorkouts.SelectedItem as Workout;
            if (selected == null)
            {
                MessageBox.Show("Выберите тренировку");
                return;
            }

            if (MessageBox.Show("Удалить тренировку?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                workouts.Remove(selected);
                SaveToFile();
                UpdateStatus();
            }
        }
    }
}