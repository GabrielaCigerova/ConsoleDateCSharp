using ConsoleDate.Services;
using Spectre.Console;
using System.Text;

namespace ConsoleDate.Models
{
    public class Game
    {
        private readonly Player _player;
        private readonly NpcCharacter _npc;
        private readonly QuestionService _questionService;
        private readonly RandomFactService _randomFactService = new RandomFactService(new HttpClient());
        private int _positivePoints;
        private int _negativePoints;
        private int _rounds;
        private int _minScoreToWin;

        public Game(Player player, NpcCharacter npc, QuestionService questionService, int rounds, int minScoreToWin)
        {
            _player = player;
            _npc = npc;
            _questionService = questionService;
            _positivePoints = 0;
            _negativePoints = 0;
            _rounds = rounds;
            _minScoreToWin = minScoreToWin;
        }

        public async Task Play()
        {
            await ShowIntro();

            for (int currentRound = 1; currentRound <= _rounds; currentRound++)
            {
               await PlayRound(currentRound);
            }

            ShowResults();
        }

        private async Task ShowIntro()
        {
            AnsiConsole.MarkupLine($"[bold yellow]Welcome {_player.Name}![/]");
            AnsiConsole.MarkupLine($"You're on a date with [bold]{_npc.Name}[/], who is a {_npc.Age}-year-old {_npc.Nationality} {_npc.Character}.");
            AnsiConsole.MarkupLine($"There will be {_rounds} rounds of questions.");
            AnsiConsole.MarkupLine($"Try to get at least {_minScoreToWin} positive responses (hearts) to win the date.\n");

            Console.Write("Starting in: ");
            for (int i = 5; i >= 1; i--)
            {
                Console.Write($"{i}");
                await Task.Delay(1000);
                Console.SetCursorPosition("Starting in: ".Length, Console.CursorTop);
            }

            Console.WriteLine("GO!");
            await Task.Delay(1000);
            Console.Clear();
        }

        private async Task PlayRound(int roundNumber)
        {
            var header = new Rule($"[darkviolet]{roundNumber}[/]");
            header.Justification = Justify.Left;
            AnsiConsole.Write(header);

            var question = _questionService.GetNextQuestion();
            if (question == null)
                return;

            AnsiConsole.MarkupLine($"[{_npc.ConsoleColor}]{_npc.Name}:[/] {question.Text}");

            var selectedAnswer = await PromptForAnswerAsync(question);

            AnsiConsole.MarkupLine($"[blue]{_player.Name}:[/] {selectedAnswer.AnswerText}");

            ValidateResponse(selectedAnswer);
            ShowFooter(roundNumber, _positivePoints, _negativePoints);

            await Task.Delay(5000);

            Console.Clear();
        }

        private async Task<Answer> PromptForAnswerAsync(Question question)
        {
            string randomFactOption = "Just say a random fact";

            var choices = question.Answers.Select(a => a.AnswerText).ToList();
            choices.Add(randomFactOption);

            var selectedAnswerText = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Choose your answer:")
                    .AddChoices(choices)
            );

            if (selectedAnswerText == randomFactOption)
            {
                var factText = await _randomFactService.GetRandomFactTextAsync();
                return new Answer
                {
                    AnswerText = factText,
                    Hobby = Hobby.Neutral,
                };
            }

            return question.Answers.First(a => a.AnswerText == selectedAnswerText);
        }

        private void ValidateResponse(Answer answer)
        {
            if (answer.Hobby == Hobby.Neutral)
            {
                var rand = new Random();
                bool liked = rand.Next(2) == 0;

                if (liked)
                {
                    _positivePoints++;
                    AnsiConsole.MarkupLine($"[{_npc.ConsoleColor}]{_npc.Name} :[/][green] That's interesting.[/] (+1 heart)");
                }
                else
                {
                    _negativePoints++;
                    AnsiConsole.MarkupLine($"[{_npc.ConsoleColor}]{_npc.Name} :[/][red] ...[/] (+0 heart)");
                }
            }
            else if (_npc.LikesAnswer(answer.Hobby))
            {
                _positivePoints++;
                AnsiConsole.MarkupLine($"[{_npc.ConsoleColor}]{_npc.Name} :[/][green] {_npc.PositiveReaction}[/] (+1 heart)");
            }
            else
            {
                _negativePoints++;
                AnsiConsole.MarkupLine($"[{_npc.ConsoleColor}]{_npc.Name} :[/][red] {_npc.NegativeReaction}[/] (+0 heart)");
            }
        }


        private void ShowResults()
        {
            AnsiConsole.MarkupLine($"\n[bold yellow]You scored {_positivePoints} heart(s).[/]");
            if (_positivePoints >= _minScoreToWin)
            {
                AnsiConsole.MarkupLine("[bold green]Congratulations! You won the date![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[bold red]Oh no, better luck next time![/]");
            }
        }

        private void ShowFooter(int roundNumber, int positivePoints, int negativePoints)
        {
            var hearts = new StringBuilder();

            for (int i = 0; i < positivePoints; i++)
                hearts.Append($"[red]<3 [/]");

            for (int i = 0; i < negativePoints; i++)
                hearts.Append($"[grey]<3 [/]");

            var footer = new Rule(hearts.ToString());
            footer.Justification = Justify.Right;
            AnsiConsole.Write(footer);
        }
    }
}