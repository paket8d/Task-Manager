using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class UI
    {
        /// <summary>
        /// основной метод, в нем вся программа
        /// </summary>
        /// <param name="taskManager">Менеджер задач</param>
        /// <param name="streams">Потоки файлового ввода/вывода</param>
        public void Run(ref TaskManager taskManager, ref Streams streams)
        {
            var mainMenu = new SelectionPrompt<string>()
                .Title("Главное меню")
                .PageSize(10)
                .AddChoices(
                [
                    "Просмотр задач",
                    "Календарь задач",
                    "Статистика",
                    "Управление задачами",
                    "Выход"
                ]);

            while (true)
            {
                AnsiConsole.Clear();
                string choice = AnsiConsole.Prompt(mainMenu);

                switch (choice)
                {
                    case "Просмотр задач":
                        ShowTaskTable(taskManager);
                        break;
                    case "Календарь задач":
                        ShowCalendar(taskManager);
                        break;
                    case "Статистика":
                        ShowStatistics(taskManager);
                        break;
                    case "Управление задачами":
                        ConsoleKeyInfo consoleKeyInfo;
                        do
                        {
                            Menu.ShowMenu();
                            consoleKeyInfo = Console.ReadKey(true);
                            Menu.Do(consoleKeyInfo, ref taskManager, ref streams);
                        } while (consoleKeyInfo.Key != ConsoleKey.Escape);
                        break;
                    case "Выход":
                        return;
                }
            }
        }

        /// <summary>
        /// Отрисовывает таблицу с задачами
        /// </summary>
        /// <param name="taskManager">Менеджер задач</param>
        void ShowTaskTable(TaskManager taskManager)
        {
            var table = new Table()
                .BorderColor(Color.Blue)
                .AddColumns("[red]Id[/]", "Название", "Описание", "Дата создания", "Дедлайн", "Статус", "Приоритет")
                .Title("Список задач", Style.Parse("bold blue"))
                .Border(TableBorder.Rounded);

            foreach (MyTask task in taskManager.Tasks)
            {
                Color statusColor;
                switch (task.Status)
                {
                    case "Done":
                        statusColor = Color.Green;
                        break;
                    case "In progress":
                        statusColor = Color.Yellow;
                        break;
                    case "Not started":
                        statusColor = Color.Red;
                        break;
                    default:
                        statusColor = Color.Grey;
                        break;
                }

                table.AddRow(
                    new Markup(task.Id.ToString()),
                    new Markup(task.Name),
                    new Markup(task.Desc),
                    new Markup(task.DateOfCreation.ToString()),
                    new Markup(task.Deadline.ToString()),
                    new Markup(task.Status),
                    new Markup(task.Priority)
                );
            }

            AnsiConsole.Write(table);
            Menu.ShowInfo("Нажмите любую клавишу, чтобы продолжить");
            Console.ReadKey();
        }

        /// <summary>
        /// Отрисовывает календарь на месяц с пометками дней с дедлайнами
        /// </summary>
        /// <param name="taskManager">Менеджер задач</param>
        void ShowCalendar(TaskManager taskManager)
        {
            bool f = false;
            int year = 0,
                month = 0;
            while (!f)
            {
                Menu.ShowMessage("Введите год и номер месяца, календарь на который вы хотите получить (через пробел):");
                string input = Console.ReadLine() ?? "";
                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 2 || parts.Length < 2)
                {
                    Menu.ShowError("Неверное количество данных");
                    continue;
                }
                if (int.TryParse(parts[0], out year))
                {
                    if (year < 1 || year > 9999)
                    {
                        Menu.ShowError("Некорректный год");
                        continue;
                    }
                }
                else continue;
                if (int.TryParse(parts[1], out month))
                {
                    if (month < 1 || month > 12)
                    {
                        Menu.ShowError("Некорректный месяц");
                        continue;
                    }
                    else f = true;
                }
                else continue;
            }
            Calendar calendar = new Calendar(year, month);
            calendar.Culture("ru-Ru");
            calendar.HeaderStyle(Style.Parse("blue bold"));
            calendar.HighlightStyle(Style.Parse("yellow bold"));

            var tasksByDay = taskManager.Tasks
                .GroupBy(t => t.Deadline.ToDateTime(new TimeOnly()))
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var date in tasksByDay.Keys)
            {
                calendar.AddCalendarEvent($"Задач: {tasksByDay[date]}", date);
            }

            AnsiConsole.Clear();
            AnsiConsole.Write(calendar);
            Menu.ShowInfo("Нажмите любую клавишу, чтобы продолжить");
            Console.ReadKey();
        }

        /// <summary>
        /// Показывает статистику задач по статусу и приоритету
        /// </summary>
        /// <param name="taskManager">Менеджер задач</param>
        void ShowStatistics(TaskManager taskManager)
        {
            var statusStats = taskManager.Tasks
                .GroupBy(t => t.Status)
                .ToDictionary(g => g.Key.ToString(), g => g.Count());

            var priorityStats = taskManager.Tasks
                .GroupBy(t => t.Priority)
                .ToDictionary(g => g.Key.ToString(), g => g.Count());

            

            BreakdownChart statusChart = new BreakdownChart()
                .FullSize()
                .AddItem("Done", statusStats.ContainsKey("Done") ? statusStats["Done"] : 0, Color.Green)
                .AddItem("In progress", statusStats.ContainsKey("In progress") ? statusStats["In progress"] : 0, Color.Yellow)
                .AddItem("Not started", statusStats.ContainsKey("Not started") ? statusStats["Not started"] : 0, Color.Red)
                .AddItem("No status", statusStats.ContainsKey("No status") ? statusStats["No status"] : 0, Color.Grey);

            BarChart priorityChart = new BarChart()
                .AddItem("High", priorityStats.ContainsKey("High") ? priorityStats["High"] : 0, Color.Red)
                .AddItem("Medium", priorityStats.ContainsKey("Medium") ? priorityStats["Medium"] : 0, Color.Yellow)
                .AddItem("Low", priorityStats.ContainsKey("Low") ? priorityStats["Low"] : 0, Color.Green)
                .AddItem("No priority", priorityStats.ContainsKey("No priority") ? priorityStats["No priority"] : 0, Color.Grey);


            AnsiConsole.Markup("[blue bold]Статистика по статусам:[/]");
            AnsiConsole.WriteLine();
            AnsiConsole.Write(statusChart);
            AnsiConsole.WriteLine();
            AnsiConsole.Markup("[blue bold]Статистика по приоритетам:[/]");
            AnsiConsole.WriteLine();
            AnsiConsole.Write(priorityChart);
            Menu.ShowInfo("Нажмите любую клавишу для возврата...");
            Console.ReadKey();
        }
    }
}
