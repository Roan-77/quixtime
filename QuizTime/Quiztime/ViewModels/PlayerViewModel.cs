using Quiztime.Models;
using Quiztime.Utilities; // Add this import for ImageHelper
using System.Windows.Media.Imaging; // Add this import for BitmapImage

namespace Quiztime.ViewModels
{
    public class PlayerViewModel : BaseViewModel
    {
        private Question? _currentQuestion;
        private bool _isShowingAnswer;
        private bool _isTimeExpired;
        private int _remainingTime;
        private bool _isQuizEnded;

        public Question? CurrentQuestion
        {
            get => _currentQuestion;
            private set 
            { 
                if(SetProperty(ref _currentQuestion, value))
                {
                    OnPropertyChanged(nameof(QuestionImage));
                }
            }
        }

        public bool IsShowingAnswer
        {
            get => _isShowingAnswer;
            private set => SetProperty(ref _isShowingAnswer, value);
        }

        public bool IsTimeExpired
        {
            get => _isTimeExpired;
            private set => SetProperty(ref _isTimeExpired, value);
        }

        public int RemainingTime
        {
            get => _remainingTime;
            private set => SetProperty(ref _remainingTime, value);
        }

        public bool IsQuizEnded
        {
            get => _isQuizEnded;
            private set => SetProperty(ref _isQuizEnded, value);
        }

        public Answer? CorrectAnswer
        {
            get
            {
                if (CurrentQuestion != null &&
                    CurrentQuestion.CorrectAnswerIndex >= 0 &&
                    CurrentQuestion.CorrectAnswerIndex < CurrentQuestion.Answers.Count)
                {
                    return CurrentQuestion.Answers[CurrentQuestion.CorrectAnswerIndex];
                }
                return null;
            }
        }

        public BitmapImage? QuestionImage
        {
            get
            {
                if (CurrentQuestion != null && !string.IsNullOrEmpty(CurrentQuestion.ImagePath))
                {
                    return ImageHelper.LoadImageFromPath(CurrentQuestion.ImagePath);
                }
                return null;
            }
        }

        public void ShowQuestion(Question question)
        {
            CurrentQuestion = question;
            IsShowingAnswer = false;
            IsTimeExpired = false;
            IsQuizEnded = false;
            RemainingTime = question.TimeInSeconds;
        }

        public void ShowAnswer(Question question)
        {
            CurrentQuestion = question;
            IsShowingAnswer = true;
            IsTimeExpired = false; // Clear the time expired state when showing answer
        }

        public void UpdateRemainingTime(int seconds)
        {
            RemainingTime = seconds;
        }

        public void NotifyTimeExpired()
        {
            IsTimeExpired = true;
        }

        public void ShowQuizEndMessage()
        {
            CurrentQuestion = null;
            IsShowingAnswer = false;
            IsTimeExpired = false;
            IsQuizEnded = true;
        }

        public void EndQuiz()
        {
            CurrentQuestion = null;
            IsShowingAnswer = false;
            IsTimeExpired = false;
            IsQuizEnded = false;
        }
    }
}