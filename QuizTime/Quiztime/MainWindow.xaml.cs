using System.Windows;
using Quiztime.Services;
using Quiztime.Views;
using Quiztime.ViewModels;

namespace Quiztime
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private NavigationService _navigationService;
        private QuizDataService _quizDataService;

        public MainWindow()
        {
            InitializeComponent();
            
            // Initialize services
            _quizDataService = new QuizDataService();
            _navigationService = new NavigationService(this, _quizDataService);
            
            // Navigate to quiz list as the starting screen
            _navigationService.NavigateTo("QuizList");
        }
    }
}