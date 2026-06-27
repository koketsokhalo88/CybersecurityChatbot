using System.Collections.Generic;
using System.Windows;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot
{
    public partial class TaskSelectionDialog : Window
    {
        public int SelectedTaskId { get; private set; }

        public TaskSelectionDialog(List<Task> tasks, string title)
        {
            InitializeComponent();
            DialogTitle.Text = title;
            TasksListBox.ItemsSource = tasks;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem is Task selectedTask)
            {
                SelectedTaskId = selectedTask.Id;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Please select a task.", "Selection Required", 
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
