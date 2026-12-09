using System.Windows;
using System.Windows.Controls;

namespace WpfApp8
{
    public partial class WorkoutWindow : Window
    {
        public Workout Result;

        public WorkoutWindow(Workout workout)
        {
            InitializeComponent();

            cbType.Items.Add("Силовая");
            cbType.Items.Add("Кардио");
            cbType.Items.Add("Функциональная");
            cbType.Items.Add("Интервальная");
            cbType.Items.Add("Восстановительная");

            Result = new Workout();
            if (workout == null)
            {
                tbTitle.Text = "Новая тренировка";
            }
            else
            {
                tbTitle.Text = "Редактирование тренировки";
                Result.Date = workout.Date;
                Result.Type = workout.Type;
                Result.Minutes = workout.Minutes;
                Result.Load = workout.Load;
                Result.Description = workout.Description;
            }

            DataContext = Result;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(dpDate) || Validation.GetHasError(cbType) ||
                Validation.GetHasError(tbMinutes) || Validation.GetHasError(tbLoad))
            {
                MessageBox.Show("Исправьте ошибки в форме");
                return;
            }

            DialogResult = true;
        }
    }
}