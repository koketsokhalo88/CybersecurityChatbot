using System;

namespace CybersecurityChatbot.Models
{
    /// <summary>
    /// Represents a completed quiz result
    /// </summary>
    public class QuizResult
    {
        public int Id { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public decimal Percentage => TotalQuestions > 0 ? (decimal)Score / TotalQuestions * 100 : 0;
        public string Feedback { get; set; }
        public DateTime CompletedAt { get; set; }

        public QuizResult(int score, int totalQuestions, string feedback)
        {
            Score = score;
            TotalQuestions = totalQuestions;
            Feedback = feedback;
            CompletedAt = DateTime.Now;
        }
    }
}
