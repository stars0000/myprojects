using Quizapp.Models;

namespace Quizapp.Services
{
    public static class QuestionFactory
    {
        private static readonly Random _random = new Random();

        public static List<Question> CreateRandomMathQuestions(int numberOfQuestions)
        {
            var questions = new List<Question>();
            var usedQuestions = new HashSet<string>();

            for (int i = 0; i < numberOfQuestions; i++)
            {
                Question question;
                int attempts = 0;

                do
                {
                    question = GenerateRandomQuestion();
                    attempts++;
                } while (usedQuestions.Contains(question.QuestionText) && attempts < 10);

                usedQuestions.Add(question.QuestionText);
                questions.Add(question);
            }

            return questions;
        }

        private static Question GenerateRandomQuestion()
        {
            int operationType = _random.Next(0, 4);

            int num1, num2, correctAnswer;
            string questionText;

            switch (operationType)
            {
                case 0: // Addition
                    num1 = _random.Next(1, 50);
                    num2 = _random.Next(1, 50);
                    correctAnswer = num1 + num2;
                    questionText = $"What is {num1} + {num2}?";
                    break;

                case 1: // Subtraction
                    num1 = _random.Next(10, 100);
                    num2 = _random.Next(1, num1);
                    correctAnswer = num1 - num2;
                    questionText = $"What is {num1} - {num2}?";
                    break;

                case 2: // Multiplication
                    num1 = _random.Next(1, 13);
                    num2 = _random.Next(1, 13);
                    correctAnswer = num1 * num2;
                    questionText = $"What is {num1} × {num2}?";
                    break;

                case 3: // Division
                    num2 = _random.Next(2, 13);
                    correctAnswer = _random.Next(2, 13);
                    num1 = num2 * correctAnswer;
                    questionText = $"What is {num1} ÷ {num2}?";
                    break;

                default:
                    num1 = _random.Next(1, 20);
                    num2 = _random.Next(1, 20);
                    correctAnswer = num1 + num2;
                    questionText = $"What is {num1} + {num2}?";
                    break;
            }

            var (options, correctIndex) = GenerateOptions(correctAnswer);
            return new Question
            {
                QuestionText = questionText,
                Options = options,
                CorrectAnswerIndex = correctIndex // Store the actual correct index after shuffling
            };
        }

        private static (List<string> options, int correctIndex) GenerateOptions(int correctAnswer)
        {
            var options = new List<string> { correctAnswer.ToString() };

            // Generate 3 wrong answers
            while (options.Count < 4)
            {
                int wrongAnswer = GenerateWrongAnswer(correctAnswer);
                string wrongAnswerStr = wrongAnswer.ToString();

                if (wrongAnswer != correctAnswer && !options.Contains(wrongAnswerStr))
                {
                    options.Add(wrongAnswerStr);
                }
            }

            // Store the correct index BEFORE shuffling
            int originalCorrectIndex = 0;

            // Shuffle the options and track where correct answer moves
            var shuffledOptions = options.OrderBy(x => _random.Next()).ToList();
            string correctAnswerStr = correctAnswer.ToString();
            int newCorrectIndex = shuffledOptions.IndexOf(correctAnswerStr);

            return (shuffledOptions, newCorrectIndex);
        }

        private static int GenerateWrongAnswer(int correctAnswer)
        {
            int variation = _random.Next(1, 8);
            bool isHigher = _random.Next(0, 2) == 0;

            int wrongAnswer = isHigher ? correctAnswer + variation : correctAnswer - variation;

            if (wrongAnswer <= 0)
            {
                wrongAnswer = correctAnswer + variation;
            }

            if (wrongAnswer == correctAnswer)
            {
                wrongAnswer = correctAnswer + variation + 1;
            }

            return wrongAnswer;
        }

        public static List<Question> CreateMathQuestions()
        {
            return CreateRandomMathQuestions(3);
        }
    }
}