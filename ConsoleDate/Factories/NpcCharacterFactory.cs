using ConsoleDate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDate.Factories
{
    public static class NpcFactory
    {
        private static readonly Random _random = new();

        private static readonly string[] MaleNames = { "Alex", "James", "Michael", "John", "David", "Robert" };
        private static readonly string[] FemaleNames = { "Emily", "Sophia", "Isabella", "Mia", "Olivia", "Ava" };
        private static readonly string[] Nationalities = { "French", "German", "Spanish", "American", "Swedish", "Italian" };

        private static readonly string[] PositiveReactions = {
            "That's awesome! I love that too!",
            "Wow, we really click!",
            "You're speaking my language!",
            "That's amazing!",
            "Are you reading my thoughts?"
        };

        private static readonly string[] NegativeReactions = {
            "Hmm, not really into that...",
            "That's not my thing, sorry.",
            "We might not have that in common.",
            "Oh, okay... I guess...",
            "Not my cup of tea, sorry."
        };

        private static readonly string[] Colors = { "red", "blue", "green", "yellow", "magenta", "cyan" };

        public static NpcCharacter CreateRandomNpc(Gender gender)
        {
            var names = gender == Gender.Man ? MaleNames : FemaleNames;
            return new NpcCharacter
            {
                Name = GetRandomItem(names),
                Age = _random.Next(20, 35),
                Nationality = GetRandomItem(Nationalities),
                Gender = gender,
                Character = GetRandomEnum<CharacterType>(),
                Hobbies = GetRandomHobbies(),
                PositiveReaction = GetRandomItem(PositiveReactions),
                NegativeReaction = GetRandomItem(NegativeReactions),
                ConsoleColor = GetRandomItem(Colors)
            };
        }

        private static TEnum GetRandomEnum<TEnum>() where TEnum : Enum
        {
            var values = Enum.GetValues(typeof(TEnum));
            return (TEnum)values.GetValue(_random.Next(values.Length))!;
        }

        private static T GetRandomItem<T>(IList<T> list)
        {
            return list[_random.Next(list.Count)];
        }

        private static List<Hobby> GetRandomHobbies()
        {
            var hobbies = new List<Hobby>();
            var values = Enum.GetValues(typeof(Hobby));
            int count = _random.Next(3, 5);

            while (hobbies.Count < count)
            {
                var hobby = (Hobby)values.GetValue(_random.Next(values.Length))!;
                if (!hobbies.Contains(hobby))
                {
                    hobbies.Add(hobby);
                }
            }

            return hobbies;
        }
    }
}
