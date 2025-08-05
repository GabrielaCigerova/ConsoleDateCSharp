using ConsoleDate.Models;
using ConsoleDate.Repositories;
using System.Text.Json;

namespace ConsoleDate.Services
{
    public class QuestionService
    {
        private readonly List<Question> _questions;
        private int _currentIndex;

        public QuestionService(string path)
        {
            _questions = QuestionRepository.LoadFromJson(path)
             .OrderBy(q => Guid.NewGuid())
             .ToList();
            _currentIndex = 0;
        }

        public Question? GetNextQuestion()
        {
            if (_currentIndex >= _questions.Count)
                return null;
            return _questions[_currentIndex++];
        }
    }
}
