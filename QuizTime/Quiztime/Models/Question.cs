using System;
using System.Collections.Generic;
using System.Linq;

namespace Quiztime.Models
{
    public class Question : BaseModel
    {
        private string _id;
        private string _text;
        private string _imagePath;
        private int _timeInSeconds;
        private List<Answer> _answers;
        private string _correctAnswerId;

        public Question()
        {
            _id = Guid.NewGuid().ToString();
            _text = string.Empty;
            _imagePath = string.Empty;
            _timeInSeconds = 30; // Default time: 30 seconds
            _answers = new List<Answer>();
            _correctAnswerId = string.Empty;
        }

        public string Id
        {
            get => _id;
            set => _id = value;
        }

        public string Text
        {
            get => _text;
            set => _text = value;
        }

        public string ImagePath
        {
            get => _imagePath;
            set => _imagePath = value;
        }

        public int TimeInSeconds
        {
            get => _timeInSeconds;
            set => _timeInSeconds = Math.Max(5, value); // Minimum 5 seconds
        }

        public List<Answer> Answers
        {
            get => _answers;
            set => _answers = value;
        }

        public string CorrectAnswerId
        {
            get => _correctAnswerId;
            set => _correctAnswerId = value;
        }
        
        public int CorrectAnswerIndex { get; internal set; }

        public Answer? GetCorrectAnswer()
        {
            return Answers.FirstOrDefault(a => a.Id == CorrectAnswerId);
        }

        public bool HasValidConfiguration()
        {
            return !string.IsNullOrWhiteSpace(Text) && 
                   Answers.Count == 4 && 
                   !string.IsNullOrWhiteSpace(CorrectAnswerId) &&
                   Answers.Any(a => a.Id == CorrectAnswerId);
        }
    }

    public class BaseModel
    {
        // Usually this class would contain a SetProperty implementation,
        // but for now we're bypassing it
    }
}