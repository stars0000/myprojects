namespace Quizapp
{
    public partial class MainPage : ContentPage
    {
        private bool _isTimerMode = false;

        public MainPage()
        {
            InitializeComponent();

            submit.Pressed += OnSubmitPressed;
            submit.Released += OnSubmitReleased;
        }

        private async void OnSubmitPressed(object sender, EventArgs e)
        {
            var button = (Button)sender;
            await button.ScaleTo(0.95, 100, Easing.SinInOut);
            button.BackgroundColor = Color.FromArgb("#0D47A1"); // Darker blue when pressed
        }

        private async void OnSubmitReleased(object sender, EventArgs e)
        {
            var button = (Button)sender;
            await button.ScaleTo(1.0, 100, Easing.SinInOut);
            button.BackgroundColor = Color.FromArgb("#2196F3"); // Original blue
        }

        private void OnQuizModeChanged(object sender, CheckedChangedEventArgs e)
        {
            if (NumberOfQuestionsRadio.IsChecked)
            {
                _isTimerMode = false;
                NumberOfQuestionsFrame.IsVisible = true;
                TimerFrame.IsVisible = false;
            }
            else if (TimerModeRadio.IsChecked)
            {
                _isTimerMode = true;
                NumberOfQuestionsFrame.IsVisible = false;
                TimerFrame.IsVisible = true;
            }
        }

        private async void OnStartQuizClicked(object sender, EventArgs e)
        {
            string userName = fullname.Text; 
            string ageText = Age.Text;

            // Validation
            if (string.IsNullOrWhiteSpace(userName))
            {
                await DisplayAlertAsync("Error", "Please enter your name", "Ok");
                return;
            }

            if (string.IsNullOrWhiteSpace(ageText) || !int.TryParse(ageText, out int age) || age <= 0)
            {
                await DisplayAlertAsync("Error", "Please enter a valid age", "Ok");
                return;
            }

            if (_isTimerMode)
            {
                // Timer Mode
                string timerText = TimerEntry.Text;
                if (string.IsNullOrWhiteSpace(timerText) || !int.TryParse(timerText, out int timerMinutes) || timerMinutes <= 0)
                {
                    await DisplayAlertAsync("Error", "Please enter a valid timer in minutes", "Ok");
                    return;
                }

                await DisplayAlertAsync("Timer Mode", 
                                      $"Get ready {userName}!\n\n" +
                                      $"Mode: Timer\n" +
                                      $"Time: {timerMinutes} minutes\n" +
                                      $"Each question: 20 seconds", 
                                      "Start!");

                // Navigate to timer mode (unlimited questions until time runs out)
                await Navigation.PushAsync(new Questionpage1(userName, -1, timerMinutes, true));
            }
            else
            {
                // Number of Questions Mode
                string questionsText = NumberOfQuestionsEntry.Text;
                if (string.IsNullOrWhiteSpace(questionsText) || !int.TryParse(questionsText, out int numberOfQuestions) || numberOfQuestions <= 0)
                {
                    await DisplayAlertAsync("Error", "Please enter a valid number of questions", "Ok");
                    return;
                }

                // Limit number of questions to available questions
                int maxQuestions = 20;
                if (numberOfQuestions > maxQuestions)
                {
                    await DisplayAlertAsync("Info", $"Maximum {maxQuestions} questions available. Setting to {maxQuestions}.", "OK");
                    numberOfQuestions = maxQuestions;
                }

                await DisplayAlertAsync("Quiz Starting", 
                                      $"Get ready {userName}!\n\n" +
                                      $"Mode: Number of Questions\n" +
                                      $"Questions: {numberOfQuestions}", 
                                      "Start!");

                // Navigate to question count mode
                await Navigation.PushAsync(new Questionpage1(userName, numberOfQuestions, 0, false));
            }
        }
    }
}