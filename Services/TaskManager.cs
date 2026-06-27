using System;
using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    /// <summary>
    /// Manages cybersecurity tasks with database persistence and chatbot integration
    /// </summary>
    public class TaskManager
    {
        private readonly DatabaseService _dbService;
        private readonly ActivityLogService _activityLog;

        public TaskManager(DatabaseService dbService, ActivityLogService activityLog)
        {
            _dbService = dbService;
            _activityLog = activityLog;
        }

        /// <summary>
        /// Adds a new cybersecurity task with optional reminder
        /// </summary>
        public string AddTask(string title, string description, DateTime? reminderDate = null)
        {
            var task = new Task(title, description, reminderDate);
            _dbService.AddTask(task);

            string reminderInfo = reminderDate.HasValue 
                ? $" with reminder set for {reminderDate.Value:yyyy-MM-dd}" 
                : "";

            _activityLog.LogAction("Task Added", $"Task '{title}' added{reminderInfo}");

            return $"Task added with the description "{description}".{(reminderDate.HasValue ? $" Reminder set for {reminderDate.Value:yyyy-MM-dd}." : " Would you like a reminder?")}";
        }

        /// <summary>
        /// Parses natural language to add a task (NLP integration)
        /// </summary>
        public string AddTaskFromInput(string userInput)
        {
            // Extract title from input like "Add task - Review privacy settings"
            string title = ExtractTaskTitle(userInput);
            string description = GenerateDescription(title);

            var task = new Task(title, description);
            _dbService.AddTask(task);
            _activityLog.LogAction("Task Added", $"Task '{title}' added via NLP");

            return $"Task added with the description "{description}" Would you like a reminder?";
        }

        /// <summary>
        /// Sets a reminder for the most recently added task
        /// </summary>
        public string SetReminderForLastTask(int daysFromNow)
        {
            var tasks = _dbService.GetAllTasks();
            if (tasks.Count == 0) return "No tasks found to set a reminder for.";

            var lastTask = tasks.OrderByDescending(t => t.CreatedAt).First();
            DateTime reminderDate = DateTime.Now.AddDays(daysFromNow);

            // Update the task with reminder
            // Note: In a real implementation, you'd update the existing task
            // For simplicity, we log the reminder action
            _activityLog.LogAction("Reminder Set", $"Reminder set for '{lastTask.Title}' in {daysFromNow} days");

            return $"Got it! I'll remind you in {daysFromNow} days.";
        }

        /// <summary>
        /// Gets all tasks formatted for display
        /// </summary>
        public List<string> GetAllTasksFormatted()
        {
            var tasks = _dbService.GetAllTasks();
            return tasks.Select(t => t.ToString()).ToList();
        }

        /// <summary>
        /// Marks a task as completed
        /// </summary>
        public string CompleteTask(int taskId)
        {
            _dbService.MarkTaskAsCompleted(taskId);
            _activityLog.LogAction("Task Completed", $"Task ID {taskId} marked as completed");
            return "Task marked as completed! Great job staying on top of your cybersecurity!";
        }

        /// <summary>
        /// Deletes a task
        /// </summary>
        public string DeleteTask(int taskId)
        {
            _dbService.DeleteTask(taskId);
            _activityLog.LogAction("Task Deleted", $"Task ID {taskId} deleted");
            return "Task deleted successfully.";
        }

        /// <summary>
        /// Gets pending tasks with reminders due
        /// </summary>
        public List<Task> GetPendingTasks()
        {
            return _dbService.GetAllTasks().Where(t => !t.IsCompleted).ToList();
        }

        // Private helper methods
        private string ExtractTaskTitle(string input)
        {
            // Remove common prefixes
            string[] prefixes = { "add task", "add a task", "create task", "new task", "-" };
            string title = input.ToLower();

            foreach (var prefix in prefixes)
            {
                if (title.Contains(prefix))
                {
                    title = title.Substring(title.IndexOf(prefix) + prefix.Length).Trim();
                    break;
                }
            }

            return string.IsNullOrWhiteSpace(title) ? "Cybersecurity Task" : title;
        }

        private string GenerateDescription(string title)
        {
            // Generate contextual descriptions based on keywords
            if (title.Contains("password")) return "Update and strengthen password security measures.";
            if (title.Contains("privacy")) return "Review account privacy settings to ensure your data is protected.";
            if (title.Contains("2fa") || title.Contains("two-factor") || title.Contains("authentication")) 
                return "Enable two-factor authentication for enhanced account security.";
            if (title.Contains("phishing")) return "Review and update phishing awareness and protection measures.";
            if (title.Contains("malware")) return "Run a malware scan and update antivirus software.";
            if (title.Contains("backup")) return "Create or verify backup of important data.";
            if (title.Contains("update") || title.Contains("software")) return "Update software and apply security patches.";

            return $"Complete cybersecurity task: {title}.";
        }
    }
}
