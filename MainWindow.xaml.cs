using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Speech.Synthesis;
using System.Windows.Shapes;
using CybersecurityChatbot.Models;
using CybersecurityChatbot.Services;

namespace CybersecurityChatbot
{
    /// <summary>
    /// MainWindow with all Part 3 features: Task Assistant, Quiz, NLP, Activity Log
    /// </summary>
    public partial class MainWindow : Window
    {
        private ChatbotEngine _chatbot;
        private DatabaseService _dbService;
        private SpeechSynthesizer _speechSynthesizer;
        private bool _isVoiceEnabled = true;
        private bool _isAwaitingName = true;
        private int _messageCount = 0;

        // Colors for message bubbles
        private readonly SolidColorBrush _botBubbleColor = new SolidColorBrush(Color.FromRgb(15, 52, 96));
        private readonly SolidColorBrush _userBubbleColor = new SolidColorBrush(Color.FromRgb(233, 69, 96));
        private readonly SolidColorBrush _botTextColor = Brushes.White;
        private readonly SolidColorBrush _userTextColor = Brushes.White;
        private readonly SolidColorBrush _accentColor = new SolidColorBrush(Color.FromRgb(0, 217, 255));

        public MainWindow()
        {
            InitializeComponent();
            InitializeServices();
            InitializeUI();
        }

        private void InitializeServices()
        {
            // Initialize database service (update credentials as needed)
            _dbService = new DatabaseService("localhost", "cyberbot_db", "root", "");

            // Test database connection
            bool dbConnected = _dbService.TestConnection();
            UpdateDBStatus(dbConnected);

            // Initialize chatbot engine
            _chatbot = new ChatbotEngine(_dbService);

            // Initialize text-to-speech
            try
            {
                _speechSynthesizer = new SpeechSynthesizer();
                _speechSynthesizer.SelectVoiceByHints(VoiceGender.Female);
                _speechSynthesizer.Volume = 80;
                _speechSynthesizer.Rate = 0;
            }
            catch
            {
                _isVoiceEnabled = false;
                VoiceStatus.Text = "🔊 Voice: Unavailable";
                VoiceStatus.Foreground = Brushes.Gray;
            }
        }

        private void InitializeUI()
        {
            // Display welcome message
            string greeting = _chatbot.GetGreeting();
            AddBotMessage(greeting);
            Speak(greeting);
        }

        // ==================== UI UPDATE METHODS ====================

        private void UpdateDBStatus(bool connected)
        {
            if (connected)
            {
                DBStatus.Text = "🗄️ DB: Connected";
                DBStatus.Foreground = _accentColor;
            }
            else
            {
                DBStatus.Text = "🗄️ DB: Offline (Memory Mode)";
                DBStatus.Foreground = new SolidColorBrush(Color.FromRgb(249, 199, 79));
            }
        }

        private void UpdateStats()
        {
            try
            {
                var tasks = _dbService.GetAllTasks();
                TasksCountText.Text = $"Tasks: {tasks.Count}";

                var quizHistory = _dbService.GetQuizHistory();
                if (quizHistory.Count > 0)
                {
                    var best = quizHistory.Max(q => q.Percentage);
                    QuizScoreText.Text = $"Best Quiz: {best:F0}%";
                }

                MessagesCountText.Text = $"Messages: {_messageCount}";
            }
            catch
            {
                // Stats unavailable in memory mode
            }
        }

        // ==================== MESSAGE DISPLAY ====================

        private void AddBotMessage(string message)
        {
            var bubble = CreateMessageBubble(message, false);
            ChatMessagesPanel.Children.Add(bubble);
            ScrollToBottom();
            _messageCount++;
        }

        private void AddUserMessage(string message)
        {
            var bubble = CreateMessageBubble(message, true);
            ChatMessagesPanel.Children.Add(bubble);
            ScrollToBottom();
            _messageCount++;
        }

        private Border CreateMessageBubble(string message, bool isUser)
        {
            var border = new Border
            {
                Background = isUser ? _userBubbleColor : _botBubbleColor,
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 5, 0, 5),
                MaxWidth = 500,
                HorizontalAlignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left
            };

            var textBlock = new TextBlock
            {
                Text = message,
                Foreground = isUser ? _userTextColor : _botTextColor,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };

            border.Child = textBlock;

            // Add subtle animation
            border.Opacity = 0;
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            border.BeginAnimation(UIElement.OpacityProperty, fadeIn);

            return border;
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer.ScrollToEnd();
        }

        // ==================== VOICE ====================

        private void Speak(string message)
        {
            if (!_isVoiceEnabled || _speechSynthesizer == null) return;

            try
            {
                // Clean message for speech (remove emojis and formatting)
                string cleanMessage = System.Text.RegularExpressions.Regex.Replace(message, @"[^\w\s.,!?-]", "");
                _speechSynthesizer.SpeakAsync(cleanMessage);
            }
            catch
            {
                // Voice fails silently
            }
        }

        // ==================== INPUT HANDLING ====================

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserInput();
        }

        private void UserInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessUserInput();
            }
        }

        private void ProcessUserInput()
        {
            string input = UserInputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            // Clear input box
            UserInputBox.Text = "";
            UserInputBox.Focus();

            // Display user message
            AddUserMessage(input);

            // Handle name input on first interaction
            if (_isAwaitingName)
            {
                _isAwaitingName = false;
                string response = _chatbot.SetUserName(input);
                AddBotMessage(response);
                Speak(response);
                UserNameText.Text = _chatbot.UserName;
                UpdateStats();
                return;
            }

            // Process through chatbot engine
            string botResponse = _chatbot.ProcessInput(input);
            AddBotMessage(botResponse);
            Speak(botResponse);

            // Update UI based on state
            UpdateUIState();
            UpdateStats();
        }

        private void UpdateUIState()
        {
            // Update topic display
            if (!string.IsNullOrEmpty(_chatbot.CurrentTopic))
            {
                CurrentTopicText.Text = $"Topic: {_chatbot.CurrentTopic}";
            }

            // Update mood (simplified)
            MoodText.Text = "Mood: Engaged";
        }

        // ==================== QUICK BUTTON HANDLERS ====================

        private void BtnTasks_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "show my tasks";
            ProcessUserInput();
        }

        private void BtnQuiz_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "start quiz";
            ProcessUserInput();
        }

        private void BtnActivity_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "show activity log";
            ProcessUserInput();
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "help";
            ProcessUserInput();
        }

        // ==================== TOPIC BUTTON HANDLERS ====================

        private void TopicPassword_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "tell me about password safety";
            ProcessUserInput();
        }

        private void TopicPhishing_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "tell me about phishing";
            ProcessUserInput();
        }

        private void TopicMalware_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "tell me about malware";
            ProcessUserInput();
        }

        private void TopicBrowsing_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "tell me about safe browsing";
            ProcessUserInput();
        }

        private void TopicSocialEng_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "tell me about social engineering";
            ProcessUserInput();
        }

        private void TopicPrivacy_Click(object sender, RoutedEventArgs e)
        {
            UserInputBox.Text = "tell me about privacy";
            ProcessUserInput();
        }

        // ==================== TASK MANAGEMENT BUTTONS ====================

        private void BtnAddTask_Click(object sender, RoutedEventArgs e)
        {
            // Show dialog for adding task
            var dialog = new TaskDialog();
            if (dialog.ShowDialog() == true)
            {
                UserInputBox.Text = $"add task - {dialog.TaskTitle}";
                if (dialog.ReminderDays > 0)
                {
                    UserInputBox.Text += $" remind me in {dialog.ReminderDays} days";
                }
                ProcessUserInput();
            }
        }

        private void BtnCompleteTask_Click(object sender, RoutedEventArgs e)
        {
            // Show task selection dialog
            try
            {
                var tasks = _dbService.GetAllTasks().Where(t => !t.IsCompleted).ToList();
                if (tasks.Count == 0)
                {
                    AddBotMessage("No pending tasks to complete!");
                    return;
                }

                var dialog = new TaskSelectionDialog(tasks, "Complete Task");
                if (dialog.ShowDialog() == true && dialog.SelectedTaskId > 0)
                {
                    string result = _chatbot.ProcessInput($"complete task {dialog.SelectedTaskId}");
                    AddBotMessage(result);
                }
            }
            catch (Exception ex)
            {
                AddBotMessage($"Error: {ex.Message}");
            }
        }

        private void BtnDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tasks = _dbService.GetAllTasks();
                if (tasks.Count == 0)
                {
                    AddBotMessage("No tasks to delete!");
                    return;
                }

                var dialog = new TaskSelectionDialog(tasks, "Delete Task");
                if (dialog.ShowDialog() == true && dialog.SelectedTaskId > 0)
                {
                    string result = _chatbot.ProcessInput($"delete task {dialog.SelectedTaskId}");
                    AddBotMessage(result);
                }
            }
            catch (Exception ex)
            {
                AddBotMessage($"Error: {ex.Message}");
            }
        }

        // ==================== VOICE BUTTON ====================

        private void VoiceButton_Click(object sender, RoutedEventArgs e)
        {
            _isVoiceEnabled = !_isVoiceEnabled;
            VoiceStatus.Text = _isVoiceEnabled ? "🔊 Voice: Ready" : "🔊 Voice: Off";
            VoiceStatus.Foreground = _isVoiceEnabled ? _accentColor : Brushes.Gray;
        }

        // ==================== TEXTBOX FOCUS ====================

        private void UserInputBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (UserInputBox.Text == "Type your message...")
            {
                UserInputBox.Text = "";
                UserInputBox.Foreground = Brushes.White;
            }
        }

        private void UserInputBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserInputBox.Text))
            {
                UserInputBox.Text = "Type your message...";
                UserInputBox.Foreground = Brushes.Gray;
            }
        }

        // ==================== WINDOW CLOSING ====================

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            _speechSynthesizer?.Dispose();
            base.OnClosing(e);
        }
    }
}
