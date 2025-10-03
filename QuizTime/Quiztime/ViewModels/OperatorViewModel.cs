using System;
using System.Windows.Input;
using System.Windows.Threading;
using Quiztime.Commands;
using Quiztime.Models;
using Quiztime.Services;

namespace Quiztime.ViewModels
{
    public class OperatorViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        private readonly PlayerViewModel _playerViewModel;
        private Quiz _quiz;
        private Question? _currentQuestion;
        private int _currentQuestionIndex = -1;
        private bool _isQuizActive = false;
        private bool _isShowingAnswer = false;
        private DispatcherTimer? _timer;
        private int _remainingTime;

        public Quiz Quiz => _quiz;

        public Question? CurrentQuestion
        {
            get => _currentQuestion;
            private set => SetProperty(ref _currentQuestion, value);
        }

        public bool IsQuizActive
        {
            get => _isQuizActive;
            private set => SetProperty(ref _isQuizActive, value);
        }

        public bool IsShowingAnswer
        {
            get => _isShowingAnswer;
            private set => SetProperty(ref _isShowingAnswer, value);
        }

        public int RemainingTime
        {
            get => _remainingTime;
            private set => SetProperty(ref _remainingTime, value);
        }

        public ICommand StartQuizCommand { get; }
        public ICommand NextQuestionCommand { get; }
        public ICommand ShowAnswerCommand { get; }
        public ICommand EndQuizCommand { get; }

        public OperatorViewModel(NavigationService navigationService, PlayerViewModel playerViewModel, Quiz quiz)
        {
            _navigationService = navigationService;
            _playerViewModel = playerViewModel;
            _quiz = quiz;

            StartQuizCommand = new RelayCommand(StartQuiz, CanStartQuiz);
            NextQuestionCommand = new RelayCommand(NextQuestion, CanGoToNextQuestion);
            ShowAnswerCommand = new RelayCommand(ShowAnswer, CanShowAnswer);
            EndQuizCommand = new RelayCommand(EndQuiz, CanEndQuiz);

            // Initialize timer
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += TimerTick;
        }

        private void TimerTick(object? sender, EventArgs e)
        {
            if (RemainingTime > 0)
            {
                RemainingTime--;
                _playerViewModel.UpdateRemainingTime(RemainingTime);

                // Keep updating the commands, as they depend on RemainingTime
                (ShowAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (NextQuestionCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
            else
            {
                _timer?.Stop();
                _playerViewModel.NotifyTimeExpired();

                // Update commands to ensure they reflect the current state
                (ShowAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (NextQuestionCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private void StartQuiz()
        {
            IsQuizActive = true;
            _currentQuestionIndex = -1;
            NextQuestion();
        }

        private bool CanStartQuiz()
        {
            return !IsQuizActive && _quiz.Questions.Count > 0;
        }

        private void NextQuestion()
        {
            _timer?.Stop();
            IsShowingAnswer = false;
            _currentQuestionIndex++;

            if (_currentQuestionIndex < _quiz.Questions.Count)
            {
                CurrentQuestion = _quiz.Questions[_currentQuestionIndex];
                RemainingTime = CurrentQuestion.TimeInSeconds;

                // Update player view
                _playerViewModel.ShowQuestion(CurrentQuestion);

                // Start timer
                _timer?.Start();

                // Update command states
                (ShowAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (NextQuestionCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
            else
            {
                // End of quiz
                // Show thank you message before returning to the quiz list
                _playerViewModel.ShowQuizEndMessage();

                // Create a timer to automatically close after 5 seconds
                var endTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(5)
                };

                endTimer.Tick += (s, e) =>
                {
                    endTimer.Stop();
                    EndQuiz();
                };

                endTimer.Start();
            }
        }

        private bool CanGoToNextQuestion()
        {
            // Allow moving to next question only when:
            // - Answer is being shown, or
            // - Time has expired, or 
            // - Starting the quiz (index = -1)
            // Disable during active question (timer running)
            return IsQuizActive && (IsShowingAnswer || _playerViewModel.IsTimeExpired || _currentQuestionIndex == -1) &&
                   !(RemainingTime > 0 && !IsShowingAnswer);
        }

        private void ShowAnswer()
        {
            _timer?.Stop();
            IsShowingAnswer = true;

            if (CurrentQuestion != null)
            {
                _playerViewModel.ShowAnswer(CurrentQuestion);
            }

            // Update command states
            (ShowAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (NextQuestionCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private bool CanShowAnswer()
        {
            // Only enable Show Answer when question is active and timer is stopped (expired)
            // or when the quiz is active but not showing an answer and the timer isn't running
            return IsQuizActive && !IsShowingAnswer && CurrentQuestion != null && RemainingTime == 0;
        }

        private void EndQuiz()
        {
            _timer?.Stop();
            IsQuizActive = false;
            CurrentQuestion = null;
            _playerViewModel.EndQuiz();
            _navigationService.NavigateTo("QuizList");
        }

        private bool CanEndQuiz()
        {
            return IsQuizActive;
        }
    }
}