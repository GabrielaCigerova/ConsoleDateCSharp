using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDate.Models
{
    public enum Gender
    {
        Man,
        Woman
    }

    public enum Preference
    {
        Man,
        Woman
    }

    public class Player
    {
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public Preference Preference { get; set; }
    }
}
