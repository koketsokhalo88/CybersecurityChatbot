using System.Windows;

namespace CybersecurityChatbot
{
    public partial class TaskDialog : Window
    {
        public string TaskTitle { get; private set; }
        public string TaskDescription { get; private set; }
        public int ReminderDays { get; private set; }

        public TaskDialog()
        {
            InitializeComponent();
            ReminderSlider.ValueChanged += ReminderSlider_ValueChanged;
        }

        private void ReminderSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ReminderDays = (int)ReminderSlider.Value;
            ReminderValueText.Text = ReminderDays == 0 ? "No reminder" : $"{ReminderDays} days";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            TaskTitle = TaskTitleBox.Text.Trim();
            TaskDescription = TaskDescriptionBox.Text.Trim();
            ReminderDays = (int)ReminderSlider.Value;

            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                MessageBox.Show("Please enter a task title.", "Validation Error", 
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
