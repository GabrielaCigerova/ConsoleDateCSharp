using System.Text.Json.Serialization;

namespace ConsoleDate.Models
{
    public class Answer
    {
        public string AnswerText { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Hobby Hobby { get; set; }
    }

    public class Question
    {
        public string Text { get; set; }
        public List<Answer> Answers { get; set; }
    }
}
