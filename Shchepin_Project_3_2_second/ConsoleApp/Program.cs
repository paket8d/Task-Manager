// Щепин Кирилл Геннадьевич, БПИ2410-2, вариант 2, B-SIDE
// Анекдот: На соревнованиях по плаванию электрик замкнул тройку лидеров
using System;
using System.Text.Json;
using ClassLibrary;
using Spectre.Console;
namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu.InputData(out TaskManager taskManager, out Streams streams);
            UI ui = new UI();
            ui.Run(ref taskManager, ref streams);
        }
    }
}
