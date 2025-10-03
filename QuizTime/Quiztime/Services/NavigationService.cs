using System;
using System.Collections.Generic;
using System.Windows;
using Quiztime.Models;
using Quiztime.ViewModels;
using Quiztime.Views;

namespace Quiztime.Services
{
    public class NavigationService
    {

        private readonly Window _mainWindow;
        private readonly Dictionary<string, Func<object?, BaseViewModel>> _viewModelFactory;
        private readonly QuizDataService _quizDataService;

        public NavigationService(Window mainWindow, QuizDataService quizDataService)
        {
            _mainWindow = mainWindow;
            _quizDataService = quizDataService;
            _viewModelFactory = new Dictionary<string, Func<object?, BaseViewModel>>
            {
                { "QuizList", (param) => new QuizListViewModel(_quizDataService, this) },
                { "QuizEditor", (param) => new QuizEditorViewModel(_quizDataService, this, param as Quiz ?? new Quiz()) }
            };
        }

        public void NavigateTo(string viewName, object? parameter = null)
        {
            switch (viewName)
            {
                case "QuizList":
                    var quizListViewModel = _viewModelFactory["QuizList"](parameter);
                    var quizListView = new QuizListView { DataContext = quizListViewModel };
                    _mainWindow.Content = quizListView;
                    break;
                case "QuizEditor":
                    var quizEditorViewModel = _viewModelFactory["QuizEditor"](parameter);
                    var quizEditorView = new QuizEditorView { DataContext = quizEditorViewModel };
                    _mainWindow.Content = quizEditorView;
                    break;
                default:
                    throw new ArgumentException($"View {viewName} is not registered.");
            }
        }

        public void OpenQuizPlay(Quiz quiz)
        {
            // Create shared player ViewModel
            var playerViewModel = new PlayerViewModel();

            // Create and show operator view and window
            var operatorViewModel = new OperatorViewModel(this, playerViewModel, quiz);
            var operatorView = new OperatorView { DataContext = operatorViewModel };
            var operatorWindow = new Window
            {
                Title = "Quiz Operator - " + quiz.Title,
                Content = operatorView,
                Width = 600,
                Height = 400
            };

            // Create and show player view and window
            var playerView = new PlayerView { DataContext = playerViewModel };
            var playerWindow = new Window
            {
                Title = "Quiz Player Display - " + quiz.Title,
                Content = playerView,
                Width = 800,
                Height = 600
            };

            operatorWindow.Show();
            playerWindow.Show();
        }
    }
}