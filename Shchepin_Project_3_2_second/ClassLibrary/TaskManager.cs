using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Text.Json.Serialization;
namespace ClassLibrary
{
    /// <summary>
    /// Менеджер задач
    /// </summary>
    public class TaskManager
    {
        [JsonPropertyName("tasks")]
        public List<MyTask> Tasks { get; set; } = new List<MyTask>();

        [JsonIgnore]
        public List<Filter> Filters { get; set; } = new List<Filter>();

        public void ShowTasks() 
        {
            if (Tasks.Count == 0)
            {
                Menu.ShowError("Задач нет");
                return;
            }
            Menu.ShowMessage("Cписок задач c текущеми фильтрами:");
            foreach (MyTask task in Tasks)
            {
                bool f = Filters.Count == 0 ? true : false;
                foreach (Filter filter in Filters)
                {
                    f |= (string.IsNullOrEmpty(filter.PriorityValue) ||
                         filter.PriorityValue == task.Priority) &&
                         (string.IsNullOrEmpty(filter.StatusValue) ||
                         filter.StatusValue == task.Status);
                }
                if (f) Console.WriteLine(task);
            }
        }

        public void AddTask()
        {
            Tasks.Add(Menu.GetTaskFromConsole(this));
            Menu.ShowMessage("Задача добавлена");
        }

        public void EditTask()
        {
            Menu.ShowMessage("Введите id задачи, которую хотите изменить:");
            while (true)
            {
                int id;
                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Menu.ShowError("Некорректный id");
                    Menu.ShowMessage("Введите id задачи, которую хотите изменить:");
                }
                for (int i = 0; i < Tasks.Count; ++i)
                {
                    if (Tasks[i].Id == id)
                    {
                        MyTask task = Tasks[i];
                        Menu.EditTaskWithConsole(this, ref task);
                        Tasks[i] = task;
                        return;
                    }
                }
                Menu.ShowError("Некорректный id");
                Menu.ShowMessage("Введите id задачи, которую хотите изменить:");
            }
        }

        public void ChangeTaskStatus()
        {
            Menu.ShowMessage("Введите id задачи, статус которой хотите изменить:");
            while (true)
            {
                int id;
                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Menu.ShowError("Некорректный id");
                    Menu.ShowMessage("Введите id задачи, статус которой хотите изменить:");
                }
                for (int i = 0; i < Tasks.Count; ++i)
                {
                    if (Tasks[i].Id == id)
                    {
                        Menu.ShowMessage("Укажите статус задачи:");
                        Tasks[i].Status = Menu.GetStatus();
                        return;
                    }
                }
                Menu.ShowError("Некорректный id");
                Menu.ShowMessage("Введите id задачи, статус которой хотите изменить:");
            }
        }

        public void RemoveTask()
        {
            Menu.ShowMessage("Введите id задачи, которую хотите удалить:");
            while (true)
            {
                int id;
                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Menu.ShowError("Некорректный id");
                    Menu.ShowMessage("Введите id задачи, которую хотите удалить:");
                }
                for (int i = 0; i < Tasks.Count; ++i)
                {
                    if (Tasks[i].Id == id)
                    {
                        Tasks.Remove(Tasks[i]);
                        return;
                    }
                }
                Menu.ShowError("Некорректный id");
                Menu.ShowMessage("Введите id задачи, которую хотите удалить:");
            }
        }

        public void Filter()
        {
            Menu.ShowMessage("Выберите действие:");
            Menu.ShowInfo("1. Добавить фильтр");
            Menu.ShowInfo("2. Удалить фильтр");
            Menu.ShowInfo("Другая клавиша. Вернуться в меню");
            ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
            switch (consoleKeyInfo.Key)
            {
                case ConsoleKey.D1:
                    AddFilter();
                    break;
                case ConsoleKey.D2:
                    DeleteFilter();
                    break;
                default:
                    break;
            }
        }

        public void AddFilter()
        {
            Menu.ShowMessage("Выберите, по какому значению вы хотите фильтровать:");
            Menu.ShowInfo("1. Статус");
            Menu.ShowInfo("2. Приоритет");
            Menu.ShowInfo("Другая клавиша. Вернуться в меню");
            ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
            switch (consoleKeyInfo.Key)
            {
                case ConsoleKey.D1:
                    AddStatusFilter();
                    break;
                case ConsoleKey.D2:
                    AddPriorityFilter();
                    break;
                default:
                    break;
            }
            Menu.ShowMessage("Фильтр добавлен");
        }

        /// <summary>
        /// Добавляет фильтр по статусу
        /// </summary>
        public void AddStatusFilter()
        {
            List<string> statuses = new List<string>
            {
                "Done",
                "In progress",
                "Not started"
            };

            Menu.ShowMessage("Доступные для установки статусы задачи:");
            for (int i = 0; i < statuses.Count; ++i)
            {
                Menu.ShowInfo($"{i + 1}. {statuses[i]}");
            }
            Menu.ShowInfo("Другая клавиша. Вернуться в меню");
            ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
            switch (consoleKeyInfo.Key)
            {
                case ConsoleKey.D1:
                    Filters.Add(new Filter("Done", null));
                    break;
                case ConsoleKey.D2:
                    Filters.Add(new Filter("In progresss", null));
                    break;
                case ConsoleKey.D3:
                    Filters.Add(new Filter("Not started", null));
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Добавляет фильтр по приоритету
        /// </summary>
        public void AddPriorityFilter()
        {
            List<string> priorities = new List<string>
            {
                "High",
                "Medium",
                "Low"
            };

            Menu.ShowMessage("Доступные для установки приоритеты задачи:");
            for (int i = 0; i < priorities.Count; ++i)
            {
                Menu.ShowInfo($"{i + 1}. {priorities[i]}");
            }
            Menu.ShowInfo("Другая клавиша. Вернуться в меню");
            ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
            switch (consoleKeyInfo.Key)
            {
                case ConsoleKey.D1:
                    Filters.Add(new Filter(null, "High"));
                    break;
                case ConsoleKey.D2:
                    Filters.Add(new Filter(null, "Medium"));
                    break;
                case ConsoleKey.D3:
                    Filters.Add(new Filter(null, "Low"));
                    break;
                default:
                    break;
            }
        }

        public void DeleteFilter()
        {
            if (Filters.Count == 0)
            {
                Menu.ShowError("Фильтров еще нет");
                return;
            }
            Menu.ShowMessage("Список примененных фильтров (выберите фильтр, который хотите удалить):");
            for (int i = 0; i < Filters.Count; ++i)
            {
                Menu.ShowInfo($"{i + 1}. {Filters[i].ToString()}");
            }
            int index = 0;
            while (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > Filters.Count)
            {
                Menu.ShowError("Некорректный ввод. Выберите номер фильтра из списка выше");
            }
            Filters.Remove(Filters[index - 1]);
            Menu.ShowMessage("Фильтр удален");
        }

        public int GiveNextId()
        {
            int maxId = 0;
            foreach (MyTask task in Tasks)
            {
                if (task.Id > maxId)
                {
                    maxId = task.Id;
                }
            }
            return maxId + 1;
        }
    }
}
