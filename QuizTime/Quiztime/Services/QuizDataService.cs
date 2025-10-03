using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Quiztime.Models;

namespace Quiztime.Services
{
    public class QuizDataService
    {
        private readonly string _dataFolderPath;
        private readonly string _quizzesFilePath;

        public QuizDataService()
        {
            _dataFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Quiztime");
            _quizzesFilePath = Path.Combine(_dataFolderPath, "quizzes.json");

            // Ensure the data directory exists
            if (!Directory.Exists(_dataFolderPath))
            {
                Directory.CreateDirectory(_dataFolderPath);
            }

            // Create empty quizzes file if it doesn't exist
            if (!File.Exists(_quizzesFilePath))
            {
                SaveQuizzes(new List<Quiz>());
            }
        }

        public List<Quiz> GetAllQuizzes()
        {
            try
            {
                string json = File.ReadAllText(_quizzesFilePath);
                var quizzes = JsonSerializer.Deserialize<List<Quiz>>(json);
                return quizzes ?? new List<Quiz>();
            }
            catch (Exception)
            {
                // If there's an error reading the file, return an empty list
                return new List<Quiz>();
            }
        }

        public Quiz? GetQuizById(string id)
        {
            var quizzes = GetAllQuizzes();
            return quizzes.Find(q => q.Id == id);
        }

        public void SaveQuiz(Quiz quiz)
        {
            var quizzes = GetAllQuizzes();
            
            // Update existing or add new
            int existingIndex = quizzes.FindIndex(q => q.Id == quiz.Id);
            if (existingIndex >= 0)
            {
                quizzes[existingIndex] = quiz;
            }
            else
            {
                quizzes.Add(quiz);
            }

            SaveQuizzes(quizzes);
        }

        public void DeleteQuiz(string id)
        {
            var quizzes = GetAllQuizzes();
            quizzes.RemoveAll(q => q.Id == id);
            SaveQuizzes(quizzes);
        }

        private void SaveQuizzes(List<Quiz> quizzes)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(quizzes, options);
            File.WriteAllText(_quizzesFilePath, json);
        }

        public string SaveImage(string sourcePath)
        {
            // Create images directory if it doesn't exist
            string imagesDirectory = Path.Combine(_dataFolderPath, "Images");
            if (!Directory.Exists(imagesDirectory))
            {
                Directory.CreateDirectory(imagesDirectory);
            }

            // Generate a unique filename
            string filename = $"{Guid.NewGuid()}{Path.GetExtension(sourcePath)}";
            string destinationPath = Path.Combine(imagesDirectory, filename);
            
            // Copy the file
            File.Copy(sourcePath, destinationPath, true);
            
            return destinationPath;
        }
    }
}