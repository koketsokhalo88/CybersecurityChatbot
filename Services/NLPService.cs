using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CybersecurityChatbot.Services
{
    /// <summary>
    /// Simulates NLP using keyword detection and string manipulation
    /// Recognizes different phrasings of user requests
    /// </summary>
    public class NLPService
    {
        // Keyword dictionaries for intent detection
        private Dictionary<string, List<string>> _intentKeywords;
        private Dictionary<string, List<string>> _cybersecurityKeywords;

        public NLPService()
        {
            InitializeKeywords();
        }

        private void InitializeKeywords()
        {
            _intentKeywords = new Dictionary<string, List<string>>
            {
                ["add_task"] = new List<string> { 
                    "add task", "add a task", "create task", "new task", 
                    "set task", "make task", "task add", "add reminder",
                    "remind me to", "remind me", "set reminder", "create reminder"
                },
                ["view_tasks"] = new List<string> { 
                    "show tasks", "view tasks", "list tasks", "my tasks", 
                    "what tasks", "see tasks", "display tasks", "tasks"
                },
                ["quiz"] = new List<string> { 
                    "quiz", "test", "game", "trivia", "challenge", 
                    "play game", "start quiz", "take quiz", "cybersecurity quiz"
                },
                ["activity_log"] = new List<string> { 
                    "activity log", "show log", "what have you done", "history",
                    "actions", "recent actions", "log", "show activity", "what did you do"
                },
                ["help"] = new List<string> { 
                    "help", "commands", "what can you do", "options", 
                    "features", "assist", "support", "guide"
                },
                ["password"] = new List<string> { 
                    "password", "passcode", "pin", "login credentials", "pwd"
                },
                ["phishing"] = new List<string> { 
                    "phishing", "scam", "fake email", "fraud", "spoofing", "suspicious email"
                },
                ["malware"] = new List<string> { 
                    "malware", "virus", "ransomware", "trojan", "spyware", "infection"
                },
                ["browsing"] = new List<string> { 
                    "browsing", "internet safety", "safe web", "online safety", "browser"
                },
                ["privacy"] = new List<string> { 
                    "privacy", "data protection", "personal data", "confidentiality", "gdpr"
                },
                ["social_engineering"] = new List<string> { 
                    "social engineering", "manipulation", "pretexting", "baiting", "human hack"
                }
            };

            _cybersecurityKeywords = new Dictionary<string, List<string>>
            {
                ["2fa"] = new List<string> { "2fa", "two-factor", "two factor", "multi-factor", "mfa", "authentication" },
                ["password"] = new List<string> { "password", "passcode", "pin" },
                ["privacy"] = new List<string> { "privacy", "private", "settings" },
                ["backup"] = new List<string> { "backup", "back up", "save data" },
                ["update"] = new List<string> { "update", "upgrade", "patch" },
                ["wifi"] = new List<string> { "wifi", "wi-fi", "network", "public network" }
            };
        }

        /// <summary>
        /// Detects the user's intent from their input
        /// </summary>
        public string DetectIntent(string userInput)
        {
            string lowerInput = userInput.ToLower().Trim();

            foreach (var intent in _intentKeywords)
            {
                foreach (var keyword in intent.Value)
                {
                    if (lowerInput.Contains(keyword))
                    {
                        return intent.Key;
                    }
                }
            }

            // Check for task-related patterns using regex
            if (Regex.IsMatch(lowerInput, @"(add|create|set|make).*(task|reminder)"))
                return "add_task";
            if (Regex.IsMatch(lowerInput, @"(remind|remember).*(me|to)"))
                return "add_task";

            return "unknown";
        }

        /// <summary>
        /// Extracts task details from natural language input
        /// </summary>
        public (string Title, string Description, int? Days) ExtractTaskDetails(string userInput)
        {
            string lowerInput = userInput.ToLower();
            string title = "";
            string description = "";
            int? days = null;

            // Extract days (e.g., "in 3 days", "tomorrow", "next week")
            var dayMatch = Regex.Match(lowerInput, @"(in\s+)?(\d+)\s*day");
            if (dayMatch.Success && int.TryParse(dayMatch.Groups[2].Value, out int d))
            {
                days = d;
            }
            if (lowerInput.Contains("tomorrow")) days = 1;
            if (lowerInput.Contains("next week")) days = 7;

            // Extract task title after keywords
            string[] taskPrefixes = { "add task", "add a task", "create task", "remind me to", "set a reminder to" };
            foreach (var prefix in taskPrefixes)
            {
                if (lowerInput.Contains(prefix))
                {
                    int startIndex = lowerInput.IndexOf(prefix) + prefix.Length;
                    title = userInput.Substring(startIndex).Trim();

                    // Remove time references from title
                    title = Regex.Replace(title, @"(in\s+\d+\s*days?|tomorrow|next week)", "").Trim();
                    title = Regex.Replace(title, @"[.,;]$", "").Trim();
                    break;
                }
            }

            // If no prefix found, try to extract meaningful content
            if (string.IsNullOrWhiteSpace(title))
            {
                title = userInput;
                foreach (var prefix in taskPrefixes)
                {
                    title = title.Replace(prefix, "", StringComparison.OrdinalIgnoreCase);
                }
                title = title.Trim();
            }

            // Generate description based on keywords
            description = GenerateContextualDescription(title);

            return (title, description, days);
        }

        /// <summary>
        /// Extracts cybersecurity topic from input for contextual responses
        /// </summary>
        public string ExtractTopic(string userInput)
        {
            string lowerInput = userInput.ToLower();

            foreach (var topic in _cybersecurityKeywords)
            {
                foreach (var keyword in topic.Value)
                {
                    if (lowerInput.Contains(keyword))
                        return topic.Key;
                }
            }

            return null;
        }

        /// <summary>
        /// Checks if input is a quiz answer (A, B, C, D, True, False, 1, 2, 3, 4)
        /// </summary>
        public bool IsQuizAnswer(string userInput)
        {
            string answer = userInput.Trim().ToUpper();
            return Regex.IsMatch(answer, @"^[A-D]$") || 
                   Regex.IsMatch(answer, @"^[1-4]$") ||
                   answer == "TRUE" || answer == "FALSE" ||
                   answer == "T" || answer == "F";
        }

        /// <summary>
        /// Normalizes user input for better matching
        /// </summary>
        public string NormalizeInput(string userInput)
        {
            // Remove extra spaces, convert to lowercase, trim punctuation
            string normalized = userInput.ToLower().Trim();
            normalized = Regex.Replace(normalized, @"\s+", " ");
            normalized = Regex.Replace(normalized, @"[?!.,;]$", "");
            return normalized;
        }

        /// <summary>
        /// Gets a list of available commands for the help feature
        /// </summary>
        public string GetHelpText()
        {
            return "Here are the things I can help you with:\n\n" +
                   "📝 Tasks:\n" +
                   "  • 'Add task - Review privacy settings'\n" +
                   "  • 'Remind me to update my password in 3 days'\n" +
                   "  • 'Show my tasks'\n\n" +
                   "🎮 Quiz:\n" +
                   "  • 'Start quiz' or 'Play game'\n\n" +
                   "📊 Activity Log:\n" +
                   "  • 'Show activity log' or 'What have you done for me?'\n\n" +
                   "🔒 Cybersecurity Topics:\n" +
                   "  • Password, Phishing, Malware, Browsing, Privacy, Social Engineering";
        }

        private string GenerateContextualDescription(string title)
        {
            string lowerTitle = title.ToLower();

            if (lowerTitle.Contains("password")) 
                return "Update and strengthen password security measures.";
            if (lowerTitle.Contains("privacy") || lowerTitle.Contains("settings")) 
                return "Review account privacy settings to ensure your data is protected.";
            if (lowerTitle.Contains("2fa") || lowerTitle.Contains("two-factor") || lowerTitle.Contains("authentication")) 
                return "Enable two-factor authentication for enhanced account security.";
            if (lowerTitle.Contains("phishing") || lowerTitle.Contains("email")) 
                return "Review and update phishing awareness and protection measures.";
            if (lowerTitle.Contains("malware") || lowerTitle.Contains("virus")) 
                return "Run a malware scan and update antivirus software.";
            if (lowerTitle.Contains("backup")) 
                return "Create or verify backup of important data.";
            if (lowerTitle.Contains("update") || lowerTitle.Contains("software")) 
                return "Update software and apply security patches.";
            if (lowerTitle.Contains("wifi") || lowerTitle.Contains("network")) 
                return "Review network security settings and use secure connections.";

            return $"Complete cybersecurity task: {title}.";
        }
    }
}
