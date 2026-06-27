using System;

namespace CybersecurityChatbot.Models
{
    /// <summary>
    /// Represents a single activity log entry
    /// </summary>
    public class ActivityLogEntry
    {
        public int Id { get; set; }
        public string ActionType { get; set; }
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }

        public ActivityLogEntry(string actionType, string description)
        {
            ActionType = actionType;
            Description = description;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Timestamp:yyyy-MM-dd HH:mm}] {ActionType}: {Description}";
        }
    }
}
