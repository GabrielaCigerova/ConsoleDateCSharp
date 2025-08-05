using ConsoleDate.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDate.Factories
{
    public static class PlayerFactory
    {
        public static Player CreatePlayer()
        {
            var name = AnsiConsole.Prompt(
                new TextPrompt<string>("What's your [green]name[/]?")
                );
            var gender = AnsiConsole.Prompt(
                new SelectionPrompt<Gender>()
                    .Title("Select your [green]gender[/]:")
                    .AddChoices(Gender.Man, Gender.Woman)
            );
            var preference = AnsiConsole.Prompt(
                new SelectionPrompt<Preference>()
                    .Title("Who are you interested in dating? [green](preference)[/]")
                    .AddChoices(Preference.Man, Preference.Woman)
            );

            var player = new Player
            {
                Name = name,
                Gender = gender,
                Preference = preference
            };
            return player;
        }
    }
}
