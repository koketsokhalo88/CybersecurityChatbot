using System;
using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbot.Models;
using CybersecurityChatbot.Services;

namespace CybersecurityChatbot.Services
{
    /// <summary>
    /// Main chatbot engine that integrates all Part 3 features with existing Part 1 & 2 functionality
    /// </summary>
    public class ChatbotEngine
    {
        private readonly DatabaseService _dbService;
        private readonly TaskManager _taskManager;
        private readonly QuizService _quizService;
        private readonly ActivityLogService _activityLog;
        private readonly NLPService _nlpService;

        // Existing Part 1 & 2 features
        private Dictionary<string, List<string>> _topicResponses;
        private List<string> _conversationHistory;
        private string _currentTopic;
        private string _userName;
        private bool _isInQuizMode;
        private bool _isAwaitingReminder;
        private string _lastTaskTitle;

        // Delegates for extensibility
        public delegate string ResponseHandler(string userInput);
        public delegate void ErrorHandler(string errorMessage);

        public string UserName => _userName;
        public string CurrentTopic => _currentTopic;
        public bool IsInQuizMode => _isInQuizMode;

        public ChatbotEngine(DatabaseService dbService)
        {
            _dbService = dbService;
            _activityLog = new ActivityLogService(dbService);
            _taskManager = new TaskManager(dbService, _activityLog);
            _quizService = new QuizService(dbService, _activityLog);
            _nlpService = new NLPService();

            InitializeTopicResponses();
            _conversationHistory = new List<string>();
            _currentTopic = null;
            _userName = null;
            _isInQuizMode = false;
            _isAwaitingReminder = false;
        }

        /// <summary>
        /// Main entry point for processing user input
        /// </summary>
        public string ProcessInput(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "I didn't quite understand that. Could you rephrase?";

            _conversationHistory.Add($"User: {userInput}");
            string normalizedInput = _nlpService.NormalizeInput(userInput);
            string response = "";

            // Check if in quiz mode first
            if (_isInQuizMode)
            {
                if (_nlpService.IsQuizAnswer(userInput))
                {
                    response = _quizService.SubmitAnswer(userInput);
                    if (_quizService.IsQuizComplete)
                        _isInQuizMode = false;
                }
                else
                {
                    response = "Please answer with A, B, C, D, True, or False.\\n\\n" + _quizService.GetCurrentQuestion();
                }
                _conversationHistory.Add($"Bot: {response}");
                return response;
            }

            // Check if awaiting reminder confirmation
            if (_isAwaitingReminder)
            {
                response = HandleReminderResponse(userInput);
                _isAwaitingReminder = false;
                _conversationHistory.Add($"Bot: {response}");
                return response;
            }

            // Detect intent using NLP
            string intent = _nlpService.DetectIntent(userInput);

            switch (intent)
            {
                case "add_task":
                    response = HandleAddTask(userInput);
                    break;
                case "view_tasks":
                    response = HandleViewTasks();
                    break;
                case "quiz":
                    response = HandleStartQuiz();
                    break;
                case "activity_log":
                    response = HandleActivityLog();
                    break;
                case "help":
                    response = _nlpService.GetHelpText();
                    break;
                case "password":
                case "phishing":
                case "malware":
                case "browsing":
                case "privacy":
                case "social_engineering":
                    response = HandleCybersecurityTopic(intent);
                    break;
                default:
                    response = HandleGeneralInput(userInput, normalizedInput);
                    break;
            }

            _conversationHistory.Add($"Bot: {response}");
            return response;
        }

        /// <summary>
        /// Initial greeting
        /// </summary>
        public string GetGreeting()
        {
            return "Welcome to the Cybersecurity Awareness Bot! What is your name?";
        }

        /// <summary>
        /// Sets the user's name
        /// </summary>
        public string SetUserName(string name)
        {
            _userName = name;
            _activityLog.LogAction("User Identified", $"User set name to '{name}'");
            return $"Nice to meet you, {name}! I am your Cybersecurity Awareness Assistant.\\n" +
                   "You can ask me about password safety, phishing, malware, safe browsing,\\n" +
                   "or social engineering. You can also say 'help' to see all features!\\n" +
                   "What would you like to know?";
        }

        // ==================== TASK HANDLERS ====================

        private string HandleAddTask(string userInput)
        {
            var (title, description, days) = _nlpService.ExtractTaskDetails(userInput);

            if (string.IsNullOrWhiteSpace(title))
            {
                return "I can help you add a task. Please tell me what task you'd like to add,\\n" +
                       "for example: 'Add task - Review privacy settings'";
            }

            _lastTaskTitle = title;

            if (days.HasValue)
            {
                DateTime reminderDate = DateTime.Now.AddDays(days.Value);
                string result = _taskManager.AddTask(title, description, reminderDate);
                return result;
            }
            else
            {
                _isAwaitingReminder = true;
                return _taskManager.AddTask(title, description);
            }
        }

        private string HandleReminderResponse(string userInput)
        {
            string lower = userInput.ToLower();

            if (lower.Contains("yes") || lower.Contains("sure") || lower.Contains("ok"))
            {
                // Extract number of days
                var match = System.Text.RegularExpressions.Regex.Match(lower, @"(\d+)");
                int days = match.Success ? int.Parse(match.Value) : 3;
                return _taskManager.SetReminderForLastTask(days);
            }
            else if (lower.Contains("no") || lower.Contains("nope"))
            {
                _activityLog.LogAction("Reminder Declined", $"No reminder set for '{_lastTaskTitle}'");
                return "No problem! Your task has been saved without a reminder.";
            }
            else
            {
                _isAwaitingReminder = true; // Still waiting
                return "Would you like a reminder? Please say 'yes' or 'no'.";
            }
        }

        private string HandleViewTasks()
        {
            var tasks = _taskManager.GetAllTasksFormatted();
            if (tasks.Count == 0)
                return "You don't have any tasks yet. Say 'add task' to create one!";

            string response = "Here are your cybersecurity tasks:\\n";
            for (int i = 0; i < tasks.Count; i++)
            {
                response += $"{i + 1}. {tasks[i]}\\n";
            }
            return response;
        }

        // ==================== QUIZ HANDLER ====================

        private string HandleStartQuiz()
        {
            _isInQuizMode = true;
            string greeting = _quizService.StartQuiz();
            return greeting;
        }

        // ==================== ACTIVITY LOG HANDLER ====================

        private string HandleActivityLog()
        {
            return _activityLog.GetRecentActivityLog(10);
        }

        // ==================== CYBERSECURITY TOPIC HANDLERS ====================

        private string HandleCybersecurityTopic(string topic)
        {
            _currentTopic = topic;
            var responses = _topicResponses[topic];
            var random = new Random();
            string response = responses[random.Next(responses.Count)];
            return response;
        }

        private string HandleGeneralInput(string userInput, string normalizedInput)
        {
            // Check for follow-up requests
            if (normalizedInput.Contains("tell me more") || normalizedInput.Contains("explain more") ||
                normalizedInput.Contains("another tip") || normalizedInput.Contains("more"))
            {
                if (!string.IsNullOrEmpty(_currentTopic) && _topicResponses.ContainsKey(_currentTopic))
                {
                    var responses = _topicResponses[_currentTopic];
                    var random = new Random();
                    return responses[random.Next(responses.Count)];
                }
                return "What topic would you like to know more about?";
            }

            // Check for name recall
            if (normalizedInput.Contains("my name") || normalizedInput.Contains("who am i"))
            {
                if (!string.IsNullOrEmpty(_userName))
                    return $"Your name is {_userName}, of course! I remember.";
                return "I don't know your name yet. What is your name?";
            }

            // Check for goodbye
            if (normalizedInput.Contains("bye") || normalizedInput.Contains("goodbye") || normalizedInput.Contains("exit"))
            {
                string name = !string.IsNullOrEmpty(_userName) ? $", {_userName}" : "";
                return $"Stay safe online{name}! Remember: think before you click!";
            }

            // Sentiment detection (simplified from Part 2)
            string sentiment = DetectSentiment(normalizedInput);
            if (sentiment == "worried")
                return "I understand your concern. Here's an immediate actionable tip: Never click suspicious links in emails. Stay informed and you'll be fine!";
            if (sentiment == "frustrated")
                return "I understand this can be frustrating. Let's break it down simply: Use strong, unique passwords and enable two-factor authentication. You've got this!";

            // Default response
            return "I'm not sure I understand. Can you try rephrasing? Or type 'help' to see what I can do!";
        }

        // ==================== SENTIMENT DETECTION ====================

        private string DetectSentiment(string input)
        {
            if (input.Contains("worried") || input.Contains("scared") || input.Contains("afraid") ||
                input.Contains("nervous") || input.Contains("anxious"))
                return "worried";
            if (input.Contains("frustrated") || input.Contains("confused") || input.Contains("stuck") ||
                input.Contains("difficult") || input.Contains("hard"))
                return "frustrated";
            if (input.Contains("happy") || input.Contains("great") || input.Contains("good") ||
                input.Contains("awesome") || input.Contains("excited"))
                return "happy";
            if (input.Contains("urgent") || input.Contains("emergency") || input.Contains("help now"))
                return "urgent";
            return "neutral";
        }

        // ==================== INITIALIZATION ====================

        private void InitializeTopicResponses()
        {
            _topicResponses = new Dictionary<string, List<string>>
            {
                ["password"] = new List<string>
                {
                    "PASSWORD SAFETY: Use a unique password for each account. A strong password is at least 12 characters with a mix of letters, numbers, and symbols. Consider using a password manager!",
                    "PASSWORD TIPS: Never share your passwords via email or text. Enable two-factor authentication (2FA) wherever possible for an extra layer of security.",
                    "PASSWORD MANAGEMENT: Change your passwords every 3-6 months. Avoid using personal information like birthdays or pet names that can be easily guessed."
                },
                ["phishing"] = new List<string>
                {
                    "PHISHING AWARENESS: Check sender email addresses carefully - scammers use slight misspellings. Hover over links before clicking to see the actual URL. Remember, staying informed is your best defense!",
                    "SPOTTING PHISHING: Look for poor grammar and spelling mistakes. Generic greetings like 'Dear Customer' instead of your name are red flags. When in doubt, contact the company directly.",
                    "PHISHING DEFENSE: Never download attachments from unknown senders. Legitimate companies won't ask for sensitive information via email. Trust your instincts!"
                },
                ["malware"] = new List<string>
                {
                    "MALWARE PROTECTION: Keep your antivirus software updated and run regular scans. Avoid downloading software from untrusted sources. Prevention is better than cure!",
                    "RANSOMWARE DEFENSE: Regularly back up your important files to an external drive or cloud storage. If infected, disconnect from the internet immediately and seek professional help.",
                    "MALWARE AWARENESS: Be cautious of pop-ups claiming your computer is infected. These are often scams. Use reputable security software and keep your operating system updated."
                },
                ["browsing"] = new List<string>
                {
                    "SAFE BROWSING: Always look for 'https://' and a padlock icon before entering sensitive information. Avoid public Wi-Fi for banking or shopping without a VPN.",
                    "BROWSER SECURITY: Keep your browser updated and clear cookies regularly. Use privacy-focused browsers or enable 'Do Not Track' settings for better protection.",
                    "ONLINE SAFETY: Be careful what you share on social media. Cybercriminals can use personal information to guess passwords or answer security questions."
                },
                ["privacy"] = new List<string>
                {
                    "PRIVACY PROTECTION: Review app permissions regularly. Many apps request access to more data than they need. Only grant necessary permissions.",
                    "DATA PROTECTION: Use encrypted messaging apps for sensitive conversations. Be mindful of what you post online - once it's out there, it's hard to remove completely.",
                    "PRIVACY SETTINGS: Review and update privacy settings on all your social media accounts monthly. Limit who can see your personal information and posts."
                },
                ["social_engineering"] = new List<string>
                {
                    "SOCIAL ENGINEERING: Be skeptical of unsolicited requests for information. Scammers often pretend to be IT support, friends, or family in distress. Always verify independently.",
                    "MANIPULATION TACTICS: Beware of urgency - scammers create false time pressure. 'Act now or lose access' is a common trick. Take time to verify before acting.",
                    "DEFENSE TIPS: Never give out personal information over the phone unless YOU initiated the call. When in doubt, hang up and call the company back using an official number."
                }
            };
        }
    }
}
