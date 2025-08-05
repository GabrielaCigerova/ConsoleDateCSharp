using ConsoleDate.Models;
using ConsoleDate.Services;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

public class QuestionServiceTests
{
        private const string TestJsonPath = "TestData/test-questions.json";

        private void CreateTestJsonFile()
        {
            var questions = new List<Question>
            {
                new Question
                {
                    Text = "What's your favorite way to spend a Sunday?",
                    Answers = new List<Answer>
                    {
                        new Answer { AnswerText = "Playing basketball with friends", Hobby = Hobby.Sports },
                        new Answer { AnswerText = "Cooking dinner", Hobby = Hobby.Cooking },
                        new Answer { AnswerText = "Listening to music", Hobby = Hobby.Music }
                    }
                }
            };

            var json = JsonSerializer.Serialize(questions, new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            });

            Directory.CreateDirectory("TestData");
            File.WriteAllText(TestJsonPath, json);
        }

        [Fact]
        public void GetNextQuestion_ShouldReturnQuestionWithCorrectAnswers()
        {
            CreateTestJsonFile();
            var service = new QuestionService(TestJsonPath);

            var question = service.GetNextQuestion();

            Assert.NotNull(question);
            Assert.Equal("What's your favorite way to spend a Sunday?", question!.Text);
            Assert.Equal(3, question.Answers.Count);
            Assert.Contains(question.Answers, a => a.Hobby == Hobby.Cooking && a.AnswerText == "Cooking dinner");
            Assert.Contains(question.Answers, a => a.Hobby == Hobby.Music);
        }
    }
