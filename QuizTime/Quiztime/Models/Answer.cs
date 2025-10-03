using System;

namespace Quiztime.Models
{
    public class Answer
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;
    }
}