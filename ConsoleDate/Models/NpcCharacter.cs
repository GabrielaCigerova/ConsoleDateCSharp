using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDate.Models
{
    public enum Hobby
    {
        Neutral,
        Sports,
        Animals,
        Movies,
        Books,
        Gaming,
        Party,
        Cars,
        Traveling,
        Cooking,
        Art,
        Fashion,
        Music
    }

    public enum CharacterType
    {
        Introvert,
        Extrovert
    }

    public class NpcCharacter
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Nationality { get; set; }
        public Gender Gender { get; set; }
        public CharacterType Character { get; set; }
        public List<Hobby> Hobbies { get; set; }
        public string PositiveReaction {  get; set; }
        public string NegativeReaction { get; set; }
        public string ConsoleColor {  get; set; }

        public bool LikesAnswer(Hobby hobby)
        {
            return Hobbies.Contains(hobby);
        }
    }
}
