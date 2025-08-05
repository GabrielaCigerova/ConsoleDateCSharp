using ConsoleDate.Models;
using ConsoleDate.Services;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.IO;

namespace ConsoleDate
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var Menu = new Menu();
            Menu.ShowMenu();
        }
    }
}
