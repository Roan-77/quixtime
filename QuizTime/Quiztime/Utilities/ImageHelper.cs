using System;
using System.IO;
using System.Windows.Media.Imaging;
using Microsoft.Win32; 
using System.Diagnostics; // Add this for Debug statements

namespace Quiztime.Utilities
{
    public static class ImageHelper
    {
        public static string? ShowImageFileDialog()
        {
            // DEBUGGING POINT #1 - Add this line
            Debug.WriteLine("ShowImageFileDialog called");
            
            // Fully qualify which OpenFileDialog to use
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif|All files (*.*)|*.*",
                Title = "Select an image"
            };
            
            try // Add a try-catch to catch any exceptions
            {
                bool? result = openFileDialog.ShowDialog();
                
                // DEBUGGING POINT #2 - Add this line
                Debug.WriteLine($"Dialog result: {result}");
                
                if (result == true)
                {
                    Debug.WriteLine($"Selected file: {openFileDialog.FileName}");
                    return openFileDialog.FileName;
                }
            }
            catch (Exception ex)
            {
                // DEBUGGING POINT #3 - Add this line
                Debug.WriteLine($"Error showing dialog: {ex.Message}");
            }
            
            Debug.WriteLine("No file selected or dialog cancelled");
            return null;
        }
        
        public static BitmapImage? LoadImageFromPath(string path)
        {
            if (!File.Exists(path))
            {
                Debug.WriteLine($"File does not exist: {path}");
                return null;
            }
                
            try
            {
                Debug.WriteLine($"Attempting to load image: {path}");
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(path);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                Debug.WriteLine("Image loaded successfully");
                return bitmap;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading image: {ex.Message}");
                return null;
            }
        }
    }
}