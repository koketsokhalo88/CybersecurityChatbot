using System;
using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    /// <summary>
    /// Manages the cybersecurity quiz mini-game with 10+ questions
    /// </summary>
    public class QuizService
    {
        private List<QuizQuestion> _questions;
        private int _currentQuestionIndex;
        private int _score;
        private readonly DatabaseService _dbService;
        private readonly ActivityLogService _activityLog;

        public int CurrentQuestionNumber => _currentQuestionIndex + 1;
        public int TotalQuestions => _questions.Count;
        public int Score => _score;
        public bool IsQuizComplete => _currentQuestionIndex >= _questions.Count;

        public QuizService(DatabaseService dbService, ActivityLogService activityLog)
        {
            _dbService = dbService;
            _activityLog = activityLog;
            InitializeQuestions();
            ResetQuiz();
        }

        /// <summary>
        /// Initializes 10+ cybersecurity quiz questions (multiple choice and true/false)
        /// </summary>
        private void InitializeQuestions()
        {
            _questions = new List<QuizQuestion>
            {
                // Multiple Choice Questions
                new QuizQuestion(
                    "What should you do if you receive an email asking for your password?",
                    new List<string> { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
                    2,
                    "Reporting phishing emails helps prevent scams and protects others. Never share passwords via email."
                ),
                new QuizQuestion(
                    "Which of the following is the strongest password?",
                    new List<string> { "Password123", "MyDog2024", "Tr0ub4dor&3!xK", "qwerty" },
                    2,
                    "A strong password uses a mix of uppercase, lowercase, numbers, and special characters with no predictable patterns."
                ),
                new QuizQuestion(
                    "What is two-factor authentication (2FA)?",
                    new List<string> { 
                        "Using two different passwords", 
                        "A security process requiring two forms of identification", 
                        "Logging in twice", 
                        "Using two devices" 
                    },
                    1,
                    "2FA adds an extra layer of security by requiring something you know (password) and something you have (phone/token)."
                ),
                new QuizQuestion(
                    "What is a common sign of a phishing website?",
                    new List<string> { 
                        "It has a professional design", 
                        "The URL has slight misspellings of a real site", 
                        "It uses HTTPS", 
                        "It has a privacy policy" 
                    },
                    1,
                        "Phishing sites often use URLs with subtle misspellings or extra characters to trick users. Always check the URL carefully."
                ),
                new QuizQuestion(
                    "What should you do before clicking a link in an email?",
                    new List<string> { 
                        "Click immediately to see what it is", 
                        "Hover over it to see the actual URL", 
                        "Forward it to a friend", 
                        "Download any attachments first" 
                    },
                    1,
                    "Hovering over links reveals the true destination URL, helping you spot malicious links before clicking."
                ),
                new QuizQuestion(
                    "Which of these is NOT a type of malware?",
                    new List<string> { "Virus", "Firewall", "Ransomware", "Trojan" },
                    1,
                    "A firewall is a security system that monitors network traffic. Viruses, ransomware, and trojans are all types of malware."
                ),
                new QuizQuestion(
                    "What is social engineering in cybersecurity?",
                    new List<string> { 
                        "Building secure social networks", 
                        "Manipulating people into revealing confidential information", 
                        "Engineering software for social media", 
                        "Creating strong passwords" 
                    },
                    1,
                    "Social engineering exploits human psychology rather than technical hacking to gain access to systems or data."
                ),
                new QuizQuestion(
                    "How often should you update your passwords?",
                    new List<string> { "Never", "Every 3-6 months", "Once a year", "Only when hacked" },
                    1,
                    "Regular password updates (every 3-6 months) reduce the risk of compromised accounts, especially for sensitive services."
                ),
                // True/False Questions
                new QuizQuestion(
                    "Public Wi-Fi networks are always safe for online banking.",
                    new List<string> { "True", "False" },
                    1,
                    "Public Wi-Fi is often unsecured. Avoid sensitive transactions on public networks or use a VPN for encryption.",
                    true
                ),
                new QuizQuestion(
                    "You should use the same password for all your accounts to remember it easily.",
                    new List<string> { "True", "False" },
                    1,
                    "Using unique passwords for each account prevents a single breach from compromising all your accounts. Use a password manager!",
                    true
                ),
                new QuizQuestion(
                    "Antivirus software alone is enough to protect against all cyber threats.",
                    new List<string> { "True", "False" },
                    1,
                    "Antivirus is important but not sufficient. You also need firewalls, regular updates, safe browsing habits, and user awareness.",
                    true
                ),
                new QuizQuestion(
                    "Backing up your data regularly helps protect against ransomware attacks.",
                    new List<string> { "True", "False" },
                    0,
                    "Regular backups ensure you can restore your data if ransomware encrypts your files. Keep backups offline or in secure cloud storage.",
                    true
                )
            };
        }

        /// <summary>
        /// Starts a new quiz session
        /// </summary>
        public string StartQuiz()
        {
            ResetQuiz();
            _activityLog.LogAction("Quiz Started", "User started a cybersecurity quiz");
            return $"Welcome to the Cybersecurity Quiz! You will answer {TotalQuestions} questions. Let's begin!\n\n" + GetCurrentQuestion();
        }

        /// <summary>
        /// Gets the current question formatted for display
        /// </summary>
        public string GetCurrentQuestion()
        {
            if (IsQuizComplete) return GetQuizResults();

            var q = _questions[_currentQuestionIndex];
            string formatted = $"Question {CurrentQuestionNumber} of {TotalQuestions}:\n{q.Question}\n\n";

            for (int i = 0; i < q.Options.Count; i++)
            {
                formatted += $"{ConvertToLetter(i)}) {q.Options[i]}\n";
            }

            return formatted;
        }

        /// <summary>
        /// Submits an answer and returns feedback
        /// </summary>
        public string SubmitAnswer(string answer)
        {
            if (IsQuizComplete) return GetQuizResults();

            int selectedIndex = ParseAnswer(answer);
            var q = _questions[_currentQuestionIndex];

            bool isCorrect = selectedIndex == q.CorrectAnswerIndex;
            if (isCorrect) _score++;

            string feedback = isCorrect 
                ? $"Correct! {q.Explanation}" 
                : $"Incorrect. The correct answer was {ConvertToLetter(q.CorrectAnswerIndex)}) {q.Options[q.CorrectAnswerIndex]}. {q.Explanation}";

            _currentQuestionIndex++;

            if (IsQuizComplete)
            {
                return feedback + "\n\n" + GetQuizResults();
            }

            return feedback + "\n\n" + GetCurrentQuestion();
        }

        /// <summary>
        /// Gets final quiz results with feedback
        /// </summary>
        public string GetQuizResults()
        {
            decimal percentage = (decimal)_score / TotalQuestions * 100;
            string feedback = GetFeedbackMessage(percentage);

            var result = new QuizResult(_score, TotalQuestions, feedback);
            _dbService.SaveQuizResult(result);
            _activityLog.LogAction("Quiz Completed", $"Score: {_score}/{TotalQuestions} ({percentage:F0}%)");

            return $"\n===== QUIZ COMPLETE =====\n" +
                   $"Your Score: {_score} out of {TotalQuestions} ({percentage:F0}%)\n" +
                   $"{feedback}\n" +
                   $"=========================\n" +
                   $"Type 'quiz' to try again!";
        }

        /// <summary>
        /// Resets the quiz state
        /// </summary>
        public void ResetQuiz()
        {
            _currentQuestionIndex = 0;
            _score = 0;
        }

        // Private helper methods
        private int ParseAnswer(string answer)
        {
            answer = answer.Trim().ToUpper();

            // Handle letter answers (A, B, C, D)
            if (answer.Length == 1 && char.IsLetter(answer[0]))
            {
                return answer[0] - 'A';
            }

            // Handle number answers (1, 2, 3, 4)
            if (int.TryParse(answer, out int num) && num >= 1 && num <= 4)
            {
                return num - 1;
            }

            // Handle true/false text
            if (answer == "TRUE" || answer == "T") return 0;
            if (answer == "FALSE" || answer == "F") return 1;

            return -1; // Invalid
        }

        private string ConvertToLetter(int index)
        {
            return ((char)('A' + index)).ToString();
        }

        private string GetFeedbackMessage(decimal percentage)
        {
            if (percentage >= 90)
                return "Excellent! You're a cybersecurity expert! 🛡️";
            if (percentage >= 70)
                return "Great job! You're a cybersecurity pro! Keep it up! 💪";
            if (percentage >= 50)
                return "Good effort! Keep learning to stay safe online! 📚";
            return "Keep learning to stay safe online! Review the topics and try again! 🌟";
        }
    }
}
