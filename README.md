 Cybersecurity Awareness Chatbot - Part 3


What's New in Part 3

 Task 1: Task Assistant with Reminders (GUI + MySQL)
- Add cybersecurity tasks with title, description, and optional reminders
- MySQL database integration for persistent storage
- View, complete, and delete tasks
- Natural language task creation (e.g., "Add task - Review privacy settings")
- Reminder setting via chat (e.g., "Remind me in 3 days")

 Task 2: Cybersecurity Mini-Game (Quiz) - GUI
- 12 questions covering all cybersecurity topics
- Mixed format: Multiple Choice (8) + True/False (4)
- Questions shown one at a time
- Immediate feedback with explanations after each answer
- Score tracking with final results and motivational feedback
- Quiz history stored in database

 Task 3: Natural Language Processing (NLP) Simulation - GUI
- Keyword-based intent detection using string.Contains() and Regex
- Recognizes different phrasings of the same request
- Handles variations like "Add a task to enable 2FA"
- Minimizes "I didn't understand" responses
- Contextual task descriptions based on cybersecurity keywords

 Task 4: Activity Log Feature - GUI
- Records all chatbot actions (tasks, reminders, quiz, NLP)
- In-memory + database storage with timestamps
- Access via "Show activity log" or "What have you done for me?"
- Displays last 5-10 actions in list format
- Full history available via database


Technologies Used

- *.NET 8.0* - Framework
- *WPF* - Windows Presentation Foundation (XAML GUI)
- *C#* - Programming language
- *MySQL* - Database for tasks, activity logs, and quiz results
- *MySql.Data* - MySQL connector for .NET
- *System.Speech* - Text-to-speech functionality
- *XAML* - GUI layout and styling



