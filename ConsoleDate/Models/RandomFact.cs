using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ConsoleDate.Models
{
    public class RandomFact
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }
    }
}
