namespace Quizapp
{
    public partial class ResultsPage : ContentPage
    {
        private int _correctAnswers;
        private int _totalQuestions;
        private string _userName;

        public ResultsPage(int correctAnswers, int totalQuestions, string userName = "User")
        {
            InitializeComponent();

            _correctAnswers = correctAnswers;
            _totalQuestions = totalQuestions;
            _userName = userName;

            DisplayResults();
        }

        private void DisplayResults()
        {
            UserNameLabel.Text = $"Congratulations, {_userName}!";
            ScoreLabel.Text = $"You answered {_correctAnswers} questions correctly out of {_totalQuestions}.";
        }

        private async void OnBackToHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}