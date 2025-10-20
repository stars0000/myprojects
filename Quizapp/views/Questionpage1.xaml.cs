using Quizapp.ViewModels;
using System.Timers;

namespace Quizapp
{
    public partial class Questionpage1 : ContentPage
    {
        private QuizViewModel viewModel;
        private string _userName;
        private int _numberOfQuestions;
        private int _timerMinutes;
        private bool _isTimerMode;
        private System.Timers.Timer _mainTimer;
        private System.Timers.Timer _questionTimer;
        private int _timeRemainingSeconds;
        private int _questionTimeRemaining = 20;
        private int _correctAnswersCount = 0;
        private int _totalQuestionsAnswered = 0;

        public Questionpage1(string userName, int numberOfQuestions, int timerMinutes, bool isTimerMode)
        {
            InitializeComponent();

            _userName = userName;
            _numberOfQuestions = numberOfQuestions;
            _timerMinutes = timerMinutes;
            _isTimerMode = isTimerMode;

            viewModel = new QuizViewModel(_isTimerMode ? -1 : _numberOfQuestions);
            this.BindingContext = viewModel;

            if (_isTimerMode)
            {
                StartMainTimer();
                StartQuestionTimer();
            }
            else
            {
                UpdateDisplay();
            }
        }

        private void StartMainTimer()
        {
            _timeRemainingSeconds = _timerMinutes * 60;
            UpdateDisplay();

            _mainTimer = new System.Timers.Timer(1000);
            _mainTimer.Elapsed += OnMainTimerElapsed;
            _mainTimer.AutoReset = true;
            _mainTimer.Start();
        }

        private void StartQuestionTimer()
        {
            _questionTimeRemaining = 20;
            UpdateDisplay();

            _questionTimer = new System.Timers.Timer(1000);
            _questionTimer.Elapsed += OnQuestionTimerElapsed;
            _questionTimer.AutoReset = true;
            _questionTimer.Start();
        }

        private void OnMainTimerElapsed(object sender, ElapsedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _timeRemainingSeconds--;
                UpdateDisplay();

                if (_timeRemainingSeconds <= 0)
                {
                    _mainTimer?.Stop();
                    _questionTimer?.Stop();
                    TimeExpired();
                }
            });
        }

        private void OnQuestionTimerElapsed(object sender, ElapsedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _questionTimeRemaining--;
                UpdateDisplay();

                if (_questionTimeRemaining <= 0)
                {
                    _questionTimer?.Stop();
                    QuestionTimeExpired();
                }
            });
        }

        private void UpdateDisplay()
        {
            if (_isTimerMode)
            {
                int totalMinutes = _timeRemainingSeconds / 60;
                int totalSeconds = _timeRemainingSeconds % 60;
                TimerLabel.Text = $"Total: {totalMinutes:00}:{totalSeconds:00} | Question: {_questionTimeRemaining}s | Score: {_correctAnswersCount}";
            }
            else
            {
                TimerLabel.Text = $"Question {_totalQuestionsAnswered + 1} of {_numberOfQuestions} | Score: {_correctAnswersCount}";
            }
        }

        private async void QuestionTimeExpired()
        {
            // Auto-advance to next question when time runs out (no alert)
            LoadNextQuestion();
        }

        private async void TimeExpired()
        {
            await NavigateToResults();
        }

        private void LoadNextQuestion()
        {
            if (_isTimerMode && _timeRemainingSeconds > 0)
            {
                viewModel.LoadNewRandomQuestion();
                _questionTimeRemaining = 20; // Reset question timer
                _totalQuestionsAnswered++;
                UpdateDisplay();

                // Restart question timer
                _questionTimer?.Stop();
                _questionTimer?.Start();
            }
        }

        private void OnAnswerClicked(object sender, EventArgs e)
        {
            if (sender is Button button && !viewModel.IsQuizComplete)
            {
                string selectedAnswer = button.Text;
                var currentQuestion = viewModel.CurrentQuestion;

                if (currentQuestion == null) return;

                int selectedIndex = currentQuestion.Options.IndexOf(selectedAnswer);

                if (selectedIndex >= 0)
                {
                    // Stop question timer in timer mode
                    if (_isTimerMode)
                    {
                        _questionTimer?.Stop();
                    }

                    // Check if answer is correct
                    bool isCorrect = viewModel.CheckAnswer(selectedIndex);

                    if (isCorrect)
                    {
                        _correctAnswersCount++;
                        // No display alert - just continue
                    }
                    else
                    {
                        // No display alert - just continue
                    }

                    _totalQuestionsAnswered++;

                    if (_isTimerMode)
                    {
                        // Timer mode: Load next question immediately
                        LoadNextQuestion();
                    }
                    else
                    {
                        // Question count mode: Use normal flow
                        bool isQuizComplete = viewModel.ProcessAnswer(selectedIndex);

                        if (isQuizComplete)
                        {
                            _ = NavigateToResults();
                        }
                        else
                        {
                            UpdateDisplay();
                        }
                    }
                }
            }
        }

        private async Task NavigateToResults()
        {
            _mainTimer?.Stop();
            _questionTimer?.Stop();

            await Navigation.PushAsync(new ResultsPage(
                _correctAnswersCount,
                _totalQuestionsAnswered,
                _userName));
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _mainTimer?.Stop();
            _mainTimer?.Dispose();
            _questionTimer?.Stop();
            _questionTimer?.Dispose();
        }
    }
}