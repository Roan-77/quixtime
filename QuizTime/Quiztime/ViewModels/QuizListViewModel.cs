using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Quiztime.Commands;
using Quiztime.Models;
using Quiztime.Services;

namespace Quiztime.ViewModels
{
    public class QuizListViewModel : BaseViewModel
    {
        private readonly QuizDataService _dataService;
        private readonly NavigationService _navigationService;
        private Quiz? _selectedQuiz;

        public ObservableCollection<Quiz> Quizzes { get; private set; } = new ObservableCollection<Quiz>();

        public Quiz? SelectedQuiz
        {
            get => _selectedQuiz;
            set
            {
                if (SetProperty(ref _selectedQuiz, value))
                {
                    // Update commands that depend on selection
                    (EditQuizCommand as RelayCommand)?.RaiseCanExecuteChanged();
                    (DeleteQuizCommand as RelayCommand)?.RaiseCanExecuteChanged();
                    (PlayQuizCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public ICommand CreateQuizCommand { get; }
        public ICommand EditQuizCommand { get; }
        public ICommand DeleteQuizCommand { get; }
        public ICommand PlayQuizCommand { get; }
        public ICommand RefreshQuizzesCommand { get; }

        public QuizListViewModel(QuizDataService dataService, NavigationService navigationService)
        {
            _dataService = dataService;
            _navigationService = navigationService;

            CreateQuizCommand = new RelayCommand(ExecuteCreateQuiz);
            EditQuizCommand = new RelayCommand(ExecuteEditQuiz, CanEditQuiz);
            DeleteQuizCommand = new RelayCommand(ExecuteDeleteQuiz, CanEditQuiz);
            PlayQuizCommand = new RelayCommand(ExecutePlayQuiz, CanEditQuiz);
            RefreshQuizzesCommand = new RelayCommand(LoadQuizzes);

            LoadQuizzes();
        }

        private void LoadQuizzes()
        {
            Quizzes.Clear();
            var quizzes = _dataService.GetAllQuizzes();
            foreach (var quiz in quizzes)
            {
                Quizzes.Add(quiz);
            }
        }

        private void ExecuteCreateQuiz()
        {
            _navigationService.NavigateTo("QuizEditor", new Quiz());
        }

        private void ExecuteEditQuiz()
        {
            if (SelectedQuiz != null)
            {
                _navigationService.NavigateTo("QuizEditor", SelectedQuiz);
            }
        }

        private bool CanEditQuiz()
        {
            return SelectedQuiz != null;
        }

        private void ExecuteDeleteQuiz()
        {
            if (SelectedQuiz != null)
            {
                _dataService.DeleteQuiz(SelectedQuiz.Id);
                LoadQuizzes();
            }
        }

        private void ExecutePlayQuiz()
        {
            if (SelectedQuiz != null)
            {
                // Start the quiz by opening both operator and player views
                _navigationService.OpenQuizPlay(SelectedQuiz);
            }
        }
    }
}