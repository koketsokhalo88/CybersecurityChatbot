using System;

namespace CybersecurityChatbot.Models
{
    /// <summary>
    /// Represents a cybersecurity task with reminder functionality
    /// </summary>
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public Task() 
        { 
            CreatedAt = DateTime.Now; 
        }

        public Task(string title, string description, DateTime? reminderDate = null)
        {
            Title = title;
            Description = description;
            ReminderDate = reminderDate;
            IsCompleted = false;
            CreatedAt = DateTime.Now;
        }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
            CompletedAt = DateTime.Now;
        }

        public override string ToString()
        {
            string status = IsCompleted ? "[Completed]" : "[Pending]";
            string reminder = ReminderDate.HasValue ? $" | Reminder: {ReminderDate.Value:yyyy-MM-dd HH:mm}" : "";
            return $"{status} {Title}{reminder}";
        }
    }
}
