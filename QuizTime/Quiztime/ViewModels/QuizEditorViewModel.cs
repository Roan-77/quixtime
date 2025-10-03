using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;
using Quiztime.Commands;
using Quiztime.Models;
using Quiztime.Services;
using Quiztime.Utilities;

namespace Quiztime.ViewModels
{
    public class QuizEditorViewModel : BaseViewModel
    {
        private readonly QuizDataService _dataService;
        private readonly NavigationService _navigationService;
        private Quiz _quiz;
        private Question? _selectedQuestion;
        private Answer? _selectedAnswer;
        private string _quizTitle = string.Empty;
        private string _quizDescription = string.Empty;
        private string _questionText = string.Empty;
        private int _questionTime = 30; // Default 30 seconds
        private string? _questionImagePath;
        private BitmapImage? _questionImage;

        public string QuizTitle
        {
            get => _quizTitle;
            set => SetProperty(ref _quizTitle, value);
        }

        public string QuizDescription
        {
            get => _quizDescription;
            set => SetProperty(ref _quizDescription, value);
        }

        public ObservableCollection<Question> Questions { get; } = new ObservableCollection<Question>();

        public Question? SelectedQuestion
        {
            get => _selectedQuestion;
            set
            {
                if (SetProperty(ref _selectedQuestion, value))
                {
                    if (value != null)
                    {
                        QuestionText = value.Text;
                        QuestionTime = value.TimeInSeconds;
                        QuestionImagePath = value.ImagePath;
                        LoadQuestionImage();
                        LoadAnswers();
                    }
                    else
                    {
                        QuestionText = string.Empty;
                        QuestionTime = 30;
                        QuestionImagePath = null;
                        QuestionImage = null;
                        Answers.Clear();
                    }

                    UpdateCommandAvailability();
                }
            }
        }

        public string QuestionText
        {
            get => _questionText;
            set
            {
                if (SetProperty(ref _questionText, value) && SelectedQuestion != null)
                {
                    SelectedQuestion.Text = value;
                }
            }
        }

        public int QuestionTime
        {
            get => _questionTime;
            set
            {
                if (SetProperty(ref _questionTime, Math.Max(5, value)) && SelectedQuestion != null)
                {
                    SelectedQuestion.TimeInSeconds = value;
                }
            }
        }

        public string? QuestionImagePath
        {
            get => _questionImagePath;
            set => SetProperty(ref _questionImagePath, value);
        }

        public BitmapImage? QuestionImage
        {
            get => _questionImage;
            set => SetProperty(ref _questionImage, value);
        }

        public ObservableCollection<Answer> Answers { get; } = new ObservableCollection<Answer>();

        public Answer? SelectedAnswer
        {
            get => _selectedAnswer;
            set
            {
                if (SetProperty(ref _selectedAnswer, value))
                {
                    UpdateCommandAvailability();
                }
            }
        }

        public bool CanAddAnswer => SelectedQuestion != null && SelectedQuestion.Answers.Count < 4;
        
        public bool HasRequiredAnswers => SelectedQuestion != null && SelectedQuestion.Answers.Count == 4;

        public ICommand SaveQuizCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddQuestionCommand { get; }
        public ICommand EditQuestionCommand { get; }
        public ICommand DeleteQuestionCommand { get; }
        public ICommand AddAnswerCommand { get; }
        public ICommand DeleteAnswerCommand { get; }
        public ICommand SetAsCorrectAnswerCommand { get; }
        public ICommand SelectImageCommand { get; }
        public ICommand RemoveImageCommand { get; }
        public ICommand IncreaseTimeCommand { get; }
        public ICommand DecreaseTimeCommand { get; }

        public QuizEditorViewModel(QuizDataService dataService, NavigationService navigationService, Quiz quiz)
        {
            _dataService = dataService;
            _navigationService = navigationService;
            _quiz = quiz;

            QuizTitle = quiz.Title;
            QuizDescription = quiz.Description;

            // Initialize questions collection
            foreach (var question in quiz.Questions)
            {
                Questions.Add(question);
            }

            // Commands
            SaveQuizCommand = new RelayCommand(SaveQuiz, CanSaveQuiz);
            CancelCommand = new RelayCommand(Cancel);
            AddQuestionCommand = new RelayCommand(AddQuestion);
            EditQuestionCommand = new RelayCommand(ApplyQuestionChanges, () => SelectedQuestion != null);
            DeleteQuestionCommand = new RelayCommand(DeleteQuestion, () => SelectedQuestion != null);
            AddAnswerCommand = new RelayCommand(AddAnswer, () => CanAddAnswer);
            DeleteAnswerCommand = new RelayCommand(DeleteAnswer, () => SelectedAnswer != null);
            SetAsCorrectAnswerCommand = new RelayCommand(SetAsCorrectAnswer, () => SelectedAnswer != null);
            SelectImageCommand = new RelayCommand(SelectImage, () => SelectedQuestion != null);
            RemoveImageCommand = new RelayCommand(RemoveImage, () => SelectedQuestion != null && !string.IsNullOrEmpty(SelectedQuestion.ImagePath));
            IncreaseTimeCommand = new RelayCommand(() => QuestionTime += 5, () => SelectedQuestion != null);
            DecreaseTimeCommand = new RelayCommand(() => QuestionTime = Math.Max(5, QuestionTime - 5), 
                                      () => SelectedQuestion != null && QuestionTime > 5);
            
            // Add this line to ensure commands are reevaluated when needed
            CommandManager.RequerySuggested += (s, e) => UpdateCommandAvailability();
        }

        // And don't forget to add this in your cleanup code if you have any
        public void Dispose()
        {
            CommandManager.RequerySuggested -= (s, e) => UpdateCommandAvailability();
        }

        private void UpdateCommandAvailability()
        {
            bool canSelectImage = SelectedQuestion != null;
            System.Diagnostics.Debug.WriteLine($"Can select image: {canSelectImage}");
            
            (EditQuestionCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteQuestionCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (AddAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SetAsCorrectAnswerCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RemoveImageCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SaveQuizCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (IncreaseTimeCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DecreaseTimeCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SelectImageCommand as RelayCommand)?.RaiseCanExecuteChanged(); // Add this line
            
            OnPropertyChanged(nameof(CanAddAnswer));
            OnPropertyChanged(nameof(HasRequiredAnswers));
        }

        private void LoadQuestionImage()
        {
            if (!string.IsNullOrEmpty(QuestionImagePath))
            {
                QuestionImage = ImageHelper.LoadImageFromPath(QuestionImagePath);
            }
            else
            {
                QuestionImage = null;
            }
        }

        private void LoadAnswers()
        {
            Answers.Clear();
            if (SelectedQuestion != null)
            {
                foreach (var answer in SelectedQuestion.Answers)
                {
                    Answers.Add(answer);
                }
            }

            UpdateCommandAvailability();
        }

        private void SaveQuiz()
        {
            _quiz.Title = QuizTitle;
            _quiz.Description = QuizDescription;
            _quiz.Questions = new System.Collections.Generic.List<Question>(Questions);
            _quiz.LastModifiedDate = DateTime.Now;

            _dataService.SaveQuiz(_quiz);
            _navigationService.NavigateTo("QuizList");
        }

        private bool CanSaveQuiz()
        {
            if (string.IsNullOrWhiteSpace(QuizTitle) || Questions.Count < 1)
            {
                return false;
            }

            // Check that all questions are properly configured
            foreach (var question in Questions)
            {
                // Each question must have 4 answers and one correct answer
                if (question.Answers.Count != 4 || string.IsNullOrEmpty(question.CorrectAnswerId))
                {
                    return false;
                }
            }

            return true;
        }

        private void Cancel()
        {
            _navigationService.NavigateTo("QuizList");
        }

        private void AddQuestion()
        {
            var newQuestion = new Question { 
                Text = "Nieuwe vraag", 
                TimeInSeconds = 30 
            };

            Questions.Add(newQuestion);
            SelectedQuestion = newQuestion;
            
            // Focus on editing the question text
            QuestionText = newQuestion.Text;
        }

        private void ApplyQuestionChanges()
        {
            if (SelectedQuestion != null)
            {
                SelectedQuestion.Text = QuestionText;
                SelectedQuestion.TimeInSeconds = QuestionTime;
                SelectedQuestion.ImagePath = QuestionImagePath ?? string.Empty;
                
                OnPropertyChanged(nameof(SelectedQuestion));
            }
        }

        private void DeleteQuestion()
        {
            if (SelectedQuestion != null)
            {
                Questions.Remove(SelectedQuestion);
                SelectedQuestion = null;
            }
        }

        private void AddAnswer()
        {
            if (SelectedQuestion != null && SelectedQuestion.Answers.Count < 4)
            {
                var newAnswer = new Answer { 
                    Text = "Nieuw antwoord", 
                    IsCorrect = SelectedQuestion.Answers.Count == 0 
                };
                
                SelectedQuestion.Answers.Add(newAnswer);
                Answers.Add(newAnswer);
                
                // If this is the first answer, set it as the correct answer
                if (SelectedQuestion.Answers.Count == 1)
                {
                    SelectedQuestion.CorrectAnswerId = newAnswer.Id;
                }
                
                SelectedAnswer = newAnswer;
                UpdateCommandAvailability();
            }
        }

        private void DeleteAnswer()
        {
            if (SelectedQuestion != null && SelectedAnswer != null)
            {
                // Check if this is the correct answer
                bool wasCorrect = SelectedAnswer.Id == SelectedQuestion.CorrectAnswerId;
                
                // Remove the answer
                SelectedQuestion.Answers.Remove(SelectedAnswer);
                Answers.Remove(SelectedAnswer);
                
                // If we removed the correct answer and there are other answers, set the first one as correct
                if (wasCorrect && SelectedQuestion.Answers.Count > 0)
                {
                    SelectedQuestion.CorrectAnswerId = SelectedQuestion.Answers[0].Id;
                    SelectedQuestion.Answers[0].IsCorrect = true;
                }
                
                SelectedAnswer = null;
                UpdateCommandAvailability();
            }
        }

        private void SetAsCorrectAnswer()
        {
            if (SelectedQuestion != null && SelectedAnswer != null)
            {
                // Reset IsCorrect on all answers
                foreach (var answer in SelectedQuestion.Answers)
                {
                    answer.IsCorrect = false;
                }
                
                // Set the selected answer as correct
                SelectedAnswer.IsCorrect = true;
                SelectedQuestion.CorrectAnswerId = SelectedAnswer.Id;
                
                // Update the UI
                LoadAnswers();
            }
        }
        
        private void SelectImage()
        {
            // DEBUGGING POINT #1 - Add this line
            System.Diagnostics.Debug.WriteLine("SelectImage method called");
            
            if (SelectedQuestion != null)
            {
                // DEBUGGING POINT #2 - Add this line
                System.Diagnostics.Debug.WriteLine("SelectedQuestion is not null");
                
                string? imagePath = ImageHelper.ShowImageFileDialog();
                System.Diagnostics.Debug.WriteLine($"Selected image path: {imagePath}");
                
                if (!string.IsNullOrEmpty(imagePath))
                {
                    try {
                        // Save the image to app storage
                        QuestionImagePath = _dataService.SaveImage(imagePath);
                        
                        // DEBUGGING POINT #3 - Add this line
                        System.Diagnostics.Debug.WriteLine($"Saved image path: {QuestionImagePath}");
                        
                        LoadQuestionImage();
                        
                        // Apply changes to the question
                        SelectedQuestion.ImagePath = QuestionImagePath;
                        
                        UpdateCommandAvailability();
                    }
                    catch (Exception ex) {
                        System.Diagnostics.Debug.WriteLine($"Error saving image: {ex.Message}");
                    }
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("SelectedQuestion is null");
            }
        }
        
        private void RemoveImage()
        {
            if (SelectedQuestion != null)
            {
                SelectedQuestion.ImagePath = string.Empty;
                QuestionImagePath = null;
                QuestionImage = null;
                
                UpdateCommandAvailability();
            }
        }
    }
}