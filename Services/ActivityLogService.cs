using System;
using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    /// <summary>
    /// Records and manages activity logs for the chatbot
    /// </summary>
    public class ActivityLogService
    {
        private readonly DatabaseService _dbService;
        private List<ActivityLogEntry> _inMemoryLogs;

        public ActivityLogService(DatabaseService dbService)
        {
            _dbService = dbService;
            _inMemoryLogs = new List<ActivityLogEntry>();
        }

        /// <summary>
        /// Logs an action to both memory and database
        /// </summary>
        public void LogAction(string actionType, string description)
        {
            var entry = new ActivityLogEntry(actionType, description);
            _inMemoryLogs.Add(entry);

            try
            {
                _dbService.AddActivityLog(entry);
            }
            catch
            {
                // If DB fails, keep in memory
            }
        }

        /// <summary>
        /// Gets recent activity logs (last 5-10 actions)
        /// </summary>
        public string GetRecentActivityLog(int count = 10)
        {
            var logs = new List<ActivityLogEntry>();

            try
            {
                logs = _dbService.GetRecentActivityLogs(count);
            }
            catch
            {
                // Fallback to in-memory logs
                logs = _inMemoryLogs.OrderByDescending(l => l.Timestamp).Take(count).ToList();
            }

            if (logs.Count == 0)
            {
                return "No recent activity to show. Try adding a task, taking the quiz, or setting a reminder!";
            }

            string result = "Here's a summary of recent actions:\n";
            int num = 1;
            foreach (var log in logs.OrderBy(l => l.Timestamp))
            {
                result += $"{num}. {log.Description}\n";
                num++;
            }

            return result;
        }

        /// <summary>
        /// Gets the full activity log history
        /// </summary>
        public string GetFullActivityLog()
        {
            try
            {
                var logs = _dbService.GetRecentActivityLogs(100); // Get up to 100

                if (logs.Count == 0)
                    return "No activity history found.";

                string result = "===== FULL ACTIVITY LOG =====\n\n";
                foreach (var log in logs.OrderBy(l => l.Timestamp))
                {
                    result += $"[{log.Timestamp:yyyy-MM-dd HH:mm}] {log.ActionType}: {log.Description}\n";
                }
                return result;
            }
            catch
            {
                return "Unable to retrieve full activity log.";
            }
        }

        /// <summary>
        /// Clears in-memory logs (database logs persist)
        /// </summary>
        public void ClearInMemoryLogs()
        {
            _inMemoryLogs.Clear();
        }
    }
}
