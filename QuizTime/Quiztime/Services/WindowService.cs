using System.Windows;
using System.Windows.Controls; // Keep this for other controls
using System.Windows.Input;
using System.Windows.Forms; // For Screen class
using System.Windows.Interop;

namespace Quiztime.Services
{
    public class WindowService
    {
        // Change parameter type to fully qualified
        public void OpenPlayerWindow(System.Windows.Controls.UserControl content)
        {
            var window = new Window
            {
                Title = "Quiztime Player",
                Content = content,
                Width = 1024,
                Height = 768,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            
            // Add methods to maximize the window
            var menuBar = new Menu();
            var viewMenu = new MenuItem { Header = "View" };
            var fullscreenItem = new MenuItem { Header = "Fullscreen (F11)" };
            
            fullscreenItem.Click += (s, e) => ToggleFullscreen(window);
            viewMenu.Items.Add(fullscreenItem);
            menuBar.Items.Add(viewMenu);
            
            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            
            Grid.SetRow(menuBar, 0);
            Grid.SetRow(content, 1);
            
            mainGrid.Children.Add(menuBar);
            mainGrid.Children.Add(content);
            
            window.Content = mainGrid;
            
            // Handle F11 key for fullscreen
            window.KeyDown += (s, e) => 
            {
                if (e.Key == Key.F11) 
                {
                    ToggleFullscreen(window);
                }
                else if (e.Key == Key.Escape && window.WindowStyle == WindowStyle.None)
                {
                    // Exit fullscreen with Escape key
                    ToggleFullscreen(window);
                }
            };

            // Set window to initially maximize on secondary monitor if available
            if (Screen.AllScreens.Length > 1)
            {
                var secondaryScreen = Screen.AllScreens[1]; // Use the second screen
                var workingArea = secondaryScreen.WorkingArea;
                
                window.Loaded += (sender, e) => {
                    var presentationSource = PresentationSource.FromVisual(window);
                    if (presentationSource != null && presentationSource.CompositionTarget != null)
                    {
                        // Convert from System.Drawing.Rectangle to WPF window positioning
                        window.Left = workingArea.Left / presentationSource.CompositionTarget.TransformToDevice.M11;
                        window.Top = workingArea.Top / presentationSource.CompositionTarget.TransformToDevice.M22;
                    }
                    
                    // Maximize the window
                    window.WindowState = WindowState.Maximized;
                };
            }
            
            window.Show();
        }
        
        private void ToggleFullscreen(Window window)
        {
            if (window.WindowState == WindowState.Maximized && window.WindowStyle == WindowStyle.None)
            {
                // Exit fullscreen
                window.WindowStyle = WindowStyle.SingleBorderWindow;
                window.WindowState = WindowState.Normal;
            }
            else
            {
                // Enter fullscreen
                window.WindowStyle = WindowStyle.None;
                window.WindowState = WindowState.Maximized;
            }
        }
    }
}