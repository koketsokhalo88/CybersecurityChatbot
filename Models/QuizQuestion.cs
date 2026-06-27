using System.Collections.Generic;

namespace CybersecurityChatbot.Models
{
    /// <summary>
    /// Represents a quiz question with multiple choice or true/false format
    /// </summary>
    public class QuizQuestion
    {
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public string Explanation { get; set; }
        public bool IsTrueFalse { get; set; }

        public QuizQuestion(string question, List<string> options, int correctAnswerIndex, string explanation, bool isTrueFalse = false)
        {
            Question = question;
            Options = options;
            CorrectAnswerIndex = correctAnswerIndex;
            Explanation = explanation;
            IsTrueFalse = isTrueFalse;
        }
    }
}
