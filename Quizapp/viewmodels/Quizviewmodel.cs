using System.ComponentModel;
using Quizapp.Models;
using Quizapp.Services;

namespace Quizapp.ViewModels
{
    public class QuizViewModel : INotifyPropertyChanged
    {
        public List<Question> Questions { get; set; }

        private Question _currentQuestion;
        public Question CurrentQuestion
        {
            get => _currentQuestion;
            set
            {
                _currentQuestion = value;
                OnPropertyChanged(nameof(CurrentQuestion));
                // Also notify that all option indices have changed
                OnPropertyChanged(nameof(CurrentQuestion.Options));
            }
        }

        public int CurrentQuestionIndex { get; set; }
        public int CorrectAnswersCount { get; set; }
        public bool IsQuizComplete => CurrentQuestionIndex >= Questions.Count && Questions.Count > 0;
        public string ProgressText => $"Question {CurrentQuestionIndex + 1} of {Questions.Count}";

        public QuizViewModel(int numberOfQuestions = 3)
        {
            if (numberOfQuestions == -1)
            {
                // Timer mode - start with one random question
                Questions = new List<Question> { GetRandomQuestion() };
            }
            else
            {
                // Number of questions mode
                Questions = QuestionFactory.CreateRandomMathQuestions(numberOfQuestions);
            }

            CurrentQuestionIndex = 0;
            if (Questions.Count > 0)
            {
                CurrentQuestion = Questions[CurrentQuestionIndex];
            }
        }

        public void LoadNewRandomQuestion()
        {
            var newQuestion = GetRandomQuestion();
            Questions.Add(newQuestion);
            CurrentQuestionIndex = Questions.Count - 1;
            CurrentQuestion = newQuestion;
        }

        private Question GetRandomQuestion()
        {
            var allQuestions = QuestionFactory.CreateRandomMathQuestions(1);
            return allQuestions[0];
        }

        public bool ProcessAnswer(int selectedIndex)
        {
            // Count correct answers
            if (selectedIndex == CurrentQuestion.CorrectAnswerIndex)
            {
                CorrectAnswersCount++;
            }

            // Move to next question
            if (CurrentQuestionIndex < Questions.Count - 1)
            {
                CurrentQuestionIndex++;
                CurrentQuestion = Questions[CurrentQuestionIndex];
                return false; // Quiz not complete
            }
            else
            {
                // Quiz complete
                CurrentQuestionIndex = Questions.Count; // Mark as complete
                CurrentQuestion = null;
                return true; // Quiz complete
            }
        }

        public bool CheckAnswer(int selectedIndex)
        {
            if (CurrentQuestion == null) return false;
            return selectedIndex == CurrentQuestion.CorrectAnswerIndex;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}