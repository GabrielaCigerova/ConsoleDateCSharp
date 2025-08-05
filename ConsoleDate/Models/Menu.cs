using ConsoleDate.Factories;
using ConsoleDate.Services;
using ConsoleDate.Utils;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDate.Models
{
    enum MenuOptions
    {
        [Description("Start the Game")]
        StartGame,

        [Description("View Game Details")]
        Details,

        [Description("Exit the Game")]
        Exit
    }
    public class Menu
    {
        public void ShowMenu()
        {
            ShowMenuChoices();
        }

        private void ShowGameTitle() 
        {
            var asciiArt = @"
                 _  _
                ( \/ )
         .---.   \  /   .-""-.
        /   6_6   \/   / 4 4 \
        \_  (__\       \_ v _/
        //   \\        //   \\
       ((     ))      ((     ))
jgs=====""===""========""===""=======
          |||            |||
           |              |
";
            var paddedArt = new Text(asciiArt, new Style(Color.LightSalmon1, Color.Black));
            var pad = new Padder(paddedArt).PadBottom(0).PadTop(1).PadLeft(10);

            var paddedTitle = new Text("ConsoleDate", new Style(Color.MistyRose3, Color.Black, Decoration.SlowBlink));
            var padTitle = new Padder(paddedTitle).PadBottom(0).PadTop(1).PadLeft(23);

            AnsiConsole.Write(pad);
            AnsiConsole.Write(padTitle);
        }
        private void ShowMenuChoices()
        {
            Console.Clear();
            ShowGameTitle();
            var options = Enum.GetValues<MenuOptions>()
                .Select(option => new
                {
                    Value = option,
                    Description = EnumUtil.GetEnumDescription(option)
                })
                .ToList();

            var selectedDescription = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .AddChoices(options.Select(o => o.Description))
            );

            resolveSelectedMenuOption(options.First(o => o.Description == selectedDescription).Value);
        }

        private void resolveSelectedMenuOption(MenuOptions option)
        {
            switch (option)
            {
                case MenuOptions.StartGame:
                    StartGame().GetAwaiter().GetResult();
                    break;
                case MenuOptions.Details:
                    break;
                case MenuOptions.Exit:
                    Environment.Exit(0);
                    break;
            }
        }

        private async Task StartGame()
        {
            var player = PlayerFactory.CreatePlayer();

            do
            {
                var questionService = new QuestionService("Data/questions.json");
                var npc = NpcFactory.CreateRandomNpc((Gender)player.Preference);
                int minimumScoreForNpc = npc.Character == CharacterType.Extrovert ? 7 : 8;

                var game = new Game(player, npc, questionService, 10, minimumScoreForNpc);
                await game.Play();

            } while (AskToReplay());

            ShowMenuChoices();
        }

        private bool AskToReplay()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Do you want to play again?[/]")
                    .AddChoices(new[] { "Yes", "No" }));

            return choice == "Yes";
        }
    }
}
