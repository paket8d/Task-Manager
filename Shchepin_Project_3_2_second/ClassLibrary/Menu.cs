using Spectre.Console;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;
namespace ClassLibrary
{
    public static class Menu
    {
        // Следующие несколько методов нужны для информативного контакта с пользователем путем вывода сообщений с акцентом на их значение
        public static void ShowMessage(string message)
        {
            AnsiConsole.Markup($"[green]{message}\n[/]");
        }

        public static void ShowInfo(string message)
        {
            AnsiConsole.Markup($"[white]{message}\n[/]");
        }

        public static void ShowError(string message)
        {
            AnsiConsole.Markup($"[red]{message}\n[/]");
        }

        public static void InputData(out TaskManager taskManager, out Streams streams)
        {
            taskManager = new TaskManager();
            streams = new Streams();
            bool f = false;
            while (!f)
            {
                try
                {
                    do
                    {
                        ShowMessage("Введите корректный путь до файла c задачами (в формате json):");
                    }
                    while (!streams.StreamReadStart(Console.ReadLine() ?? ""));
                    taskManager = JsonSerializer.Deserialize<TaskManager?>(streams.sr.ReadToEnd()) ?? new TaskManager();
                    f = true;
                    ShowMessage("Данные из файла считаны");
                }
                catch (FileNotFoundException ex)
                {
                    ShowError($"Ошибка: {ex.Message}");
                }
                catch (JsonException ex)
                {
                    ShowError($"Ошибка парсинга JSON: {ex.Message}");
                }
                catch (ValidationException ex)
                {
                    ShowError($"Ошибка валидации: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ShowError($"Непредвиденная ошибка: {ex.Message}");
                }
                streams.StreamReadEnd();
            }
            ShowMessage("Нажмите любую клавишу чтобы продолжить");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Меню для взаимодействия с данными
        /// </summary>
        public static void ShowMenu()
        {
            ShowMessage("Выберите действие:");
            ShowInfo("1. Просмотреть список задач");
            ShowInfo("2. Добавить задачу");
            ShowInfo("3. Отредактировать задачу");
            ShowInfo("4. Изменить статус задачи");
            ShowInfo("5. Удалить задачу");
            ShowInfo("6. Отфильтровать список задач");
            ShowInfo("Escape. Сохранить изменения и вернуться в основное меню");
        }

        /// <summary>
        /// Считывание данных о новой задаче с консоли
        /// </summary>
        /// <param name="taskManager">Менеджер задач</param>
        /// <returns>Задача</returns>
        public static MyTask GetTaskFromConsole(TaskManager taskManager)
        {
            string? name = GetStringFieldFromConsole("name");
            string? desc = GetStringFieldFromConsole("desc");
            DateOnly? dateOfCreation = GetDateFieldFromConsole("dateOfCreation");
            DateOnly? deadline = GetDateFieldFromConsole("deadline");
            string? status = GetStringFieldFromConsole("status");
            string? priority = GetStringFieldFromConsole("priority");
            MyTask task = new MyTask()
            {
                Id = taskManager.GiveNextId(),
                Name = string.IsNullOrEmpty(name) ? "No name" : name,
                Desc = string.IsNullOrEmpty(desc) ? "No description" : desc,
                DateOfCreation = dateOfCreation ?? DateOnly.MinValue,
                Deadline = deadline ?? DateOnly.MinValue,
                Status = string.IsNullOrEmpty(status) ? "No status" : status,
                Priority = string.IsNullOrEmpty(priority) ? "No priority" : priority
            };
            return task;
        }

        /// <summary>
        /// Считывание данных для редактирования задачи с консоли
        /// </summary>
        /// <param name="taskManager">Менеджер задач</param>
        /// <param name="task">Редактируемая адача</param>
        public static void EditTaskWithConsole(TaskManager taskManager, ref MyTask task)
        {
            string? name = GetStringFieldFromConsole("name");
            string? desc = GetStringFieldFromConsole("desc");
            DateOnly? dateOfCreation = GetDateFieldFromConsole("dateOfCreation");
            DateOnly? deadline = GetDateFieldFromConsole("deadline");
            string? status = GetStringFieldFromConsole("status");
            string? priority = GetStringFieldFromConsole("priority");

            task.Name = string.IsNullOrEmpty(name) ? "No name" : name;
            task.Desc = string.IsNullOrEmpty(desc) ? "No description" : desc;
            task.DateOfCreation = dateOfCreation ?? DateOnly.MinValue;
            task.Deadline = deadline ?? DateOnly.MinValue;
            task.Status = string.IsNullOrEmpty(status) ? "No status" : status;
            task.Priority = string.IsNullOrEmpty(priority) ? "No priority" : priority;
        }

        /// <summary>
        /// Получение с консоли данных о поле типа DateOnly
        /// </summary>
        /// <param name="propertyName">Идентификатор свойства, которое считывается</param>
        /// <returns>Дата</returns>
        static DateOnly? GetDateFieldFromConsole(string propertyName)
        {
            string message = string.Empty;
            switch (propertyName)
            {
                case "dateOfCreation":
                    message = "Введите дату создания задачи (в формате dd.MM.yyyy):";
                    break;
                case "deadline":
                    message = "Введите дедлайн задачи (в формате dd.MM.yyyy):";
                    break;
            }
            ShowMessage(message);
            string? dateAsString = Console.ReadLine();
            DateOnly date = DateOnly.MinValue;
            bool f = false;
            do
            {
                if (string.IsNullOrEmpty(dateAsString)) return null;
                f = DateOnly.TryParse(dateAsString, out date);
                if (!f)
                {
                    ShowError("Ошибка: неверный формат даты. Попробуйте снова.");
                    dateAsString = Console.ReadLine();
                }
            } while (!f);
            return date;
        }

        /// <summary>
        /// Получение с консоли данных о поле типа string
        /// </summary>
        /// <param name="propertyName">Идентификатор свойства, которое считывается</param>
        /// <returns>Строка</returns>
        static string? GetStringFieldFromConsole(string propertyName)
        {
            string message = string.Empty;
            switch (propertyName)
            {
                case "name":
                    message = "Введите название задачи:";
                    break;
                case "desc":
                    message = "Введите описание задачи:";
                    break;
                case "status":
                    message = "Укажите статус задачи:";
                    break;
                case "priority":
                    message = "Укажите приоритет задачи:";
                    break;
            }
            ShowMessage(message);
            string? propertyValue = null;
            switch (propertyName)
            {
                case "name":
                    propertyValue = Console.ReadLine();
                    break;
                case "desc":
                    propertyValue = Console.ReadLine();
                    break;
                case "status":
                    propertyValue = GetStatus();
                    break;
                case "priority":
                    propertyValue = GetPriority();
                    break;
            }
            return propertyValue;
        }

        /// <summary>
        /// Получить значение статуса задачи из консоли
        /// </summary>
        /// <returns>Значение статуса задачи из консоли</returns>
        public static string? GetStatus()
        {
            ShowInfo("1. Done");
            ShowInfo("2. In progress");
            ShowInfo("3. Not started");
            ShowInfo("Другая клавиша. No status");
            ConsoleKeyInfo status = Console.ReadKey(true);
            switch (status.Key)
            {
                case ConsoleKey.D1:
                    return "Done";
                case ConsoleKey.D2:
                    return "In progress";
                case ConsoleKey.D3:
                    return "Postponed";
                default:
                    return "No status";
            }
        }

        /// <summary>
        /// Получить значение приоритета задачи из консоли
        /// </summary>
        /// <returns>Значение приоритета задачи из консоли</returns>
        public static string? GetPriority()
        {
            ShowInfo("1. High");
            ShowInfo("2. Medium");
            ShowInfo("3. Low");
            ShowInfo("Другая клавиша. No priority");
            ConsoleKeyInfo status = Console.ReadKey(true);
            switch (status.Key)
            {
                case ConsoleKey.D1:
                    return "High";
                case ConsoleKey.D2:
                    return "Medium";
                case ConsoleKey.D3:
                    return "Low";
                default:
                    return "No priority";
            }
        }

        public static void OutputData(TaskManager taskManager, ref Streams streams)
        {
            do
            {
                ShowMessage("Введите корректный путь до файла c задачами (в формате json):");
            }
            while (!streams.StreamWriteStart(Console.ReadLine() ?? ""));
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            streams.sw.WriteLine(JsonSerializer.Serialize<TaskManager?>(taskManager, options));
            streams.StreamWriteEnd();
            ShowMessage("Данные записаны в файл");
        }

        public static void Do(ConsoleKeyInfo inputKey, ref TaskManager taskManager, ref Streams streams)
        {
            switch (inputKey.Key)
            {
                case ConsoleKey.D1:
                    taskManager.ShowTasks();
                    break;
                case ConsoleKey.D2:
                    taskManager.AddTask();
                    break;
                case ConsoleKey.D3:
                    taskManager.EditTask();
                    break;
                case ConsoleKey.D4:
                    taskManager.ChangeTaskStatus();
                    break;
                case ConsoleKey.D5:
                    taskManager.RemoveTask();
                    break;
                case ConsoleKey.D6:
                    taskManager.Filter();
                    break;
                case ConsoleKey.Escape:
                    OutputData(taskManager, ref streams);
                    break;
                default:
                    ShowError("Нажатая клавиша не соответствует поддерживаемому действию");
                    break;
            }
        }
    }
}