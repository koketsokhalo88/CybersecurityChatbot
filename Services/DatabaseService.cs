using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    /// <summary>
    /// Handles all MySQL database operations for Task Assistant, Activity Log, and Quiz
    /// </summary>
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string server = "localhost", string database = "cyberbot_db", 
                               string username = "root", string password = "")
        {
            _connectionString = $"Server={server};Database={database};Uid={username};Pwd={password};";
        }

        // Test connection
        public bool TestConnection()
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // ==================== TASK OPERATIONS ====================

        public void AddTask(Task task)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO tasks (title, description, reminder_date, is_completed, created_at) 
                                  VALUES (@title, @description, @reminderDate, @isCompleted, @createdAt)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", task.Title);
                    cmd.Parameters.AddWithValue("@description", task.Description);
                    cmd.Parameters.AddWithValue("@reminderDate", task.ReminderDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@isCompleted", task.IsCompleted);
                    cmd.Parameters.AddWithValue("@createdAt", task.CreatedAt);
                    cmd.ExecuteNonQuery();
                    task.Id = (int)cmd.LastInsertedId;
                }
            }
        }

        public List<Task> GetAllTasks()
        {
            var tasks = new List<Task>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM tasks ORDER BY created_at DESC";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tasks.Add(MapTask(reader));
                    }
                }
            }
            return tasks;
        }

        public void MarkTaskAsCompleted(int taskId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE tasks SET is_completed = TRUE, completed_at = @completedAt WHERE id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@completedAt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteTask(int taskId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM tasks WHERE id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== ACTIVITY LOG OPERATIONS ====================

        public void AddActivityLog(ActivityLogEntry entry)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO activity_log (action_type, description, action_timestamp) 
                                  VALUES (@actionType, @description, @timestamp)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@actionType", entry.ActionType);
                    cmd.Parameters.AddWithValue("@description", entry.Description);
                    cmd.Parameters.AddWithValue("@timestamp", entry.Timestamp);
                    cmd.ExecuteNonQuery();
                    entry.Id = (int)cmd.LastInsertedId;
                }
            }
        }

        public List<ActivityLogEntry> GetRecentActivityLogs(int limit = 10)
        {
            var logs = new List<ActivityLogEntry>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM activity_log ORDER BY action_timestamp DESC LIMIT @limit";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@limit", limit);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logs.Add(MapActivityLog(reader));
                        }
                    }
                }
            }
            return logs;
        }

        // ==================== QUIZ RESULT OPERATIONS ====================

        public void SaveQuizResult(QuizResult result)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO quiz_results (score, total_questions, percentage, feedback, completed_at) 
                                  VALUES (@score, @total, @percentage, @feedback, @completedAt)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@score", result.Score);
                    cmd.Parameters.AddWithValue("@total", result.TotalQuestions);
                    cmd.Parameters.AddWithValue("@percentage", result.Percentage);
                    cmd.Parameters.AddWithValue("@feedback", result.Feedback);
                    cmd.Parameters.AddWithValue("@completedAt", result.CompletedAt);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<QuizResult> GetQuizHistory()
        {
            var results = new List<QuizResult>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM quiz_results ORDER BY completed_at DESC";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(MapQuizResult(reader));
                    }
                }
            }
            return results;
        }

        // ==================== HELPER METHODS ====================

        private Task MapTask(MySqlDataReader reader)
        {
            return new Task
            {
                Id = reader.GetInt32("id"),
                Title = reader.GetString("title"),
                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description"),
                ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder_date")) ? (DateTime?)null : reader.GetDateTime("reminder_date"),
                IsCompleted = reader.GetBoolean("is_completed"),
                CreatedAt = reader.GetDateTime("created_at"),
                CompletedAt = reader.IsDBNull(reader.GetOrdinal("completed_at")) ? (DateTime?)null : reader.GetDateTime("completed_at")
            };
        }

        private ActivityLogEntry MapActivityLog(MySqlDataReader reader)
        {
            return new ActivityLogEntry(
                reader.GetString("action_type"),
                reader.GetString("description")
            )
            {
                Id = reader.GetInt32("id"),
                Timestamp = reader.GetDateTime("action_timestamp")
            };
        }

        private QuizResult MapQuizResult(MySqlDataReader reader)
        {
            return new QuizResult(
                reader.GetInt32("score"),
                reader.GetInt32("total_questions"),
                reader.GetString("feedback")
            )
            {
                Id = reader.GetInt32("id"),
                CompletedAt = reader.GetDateTime("completed_at")
            };
        }
    }
}
