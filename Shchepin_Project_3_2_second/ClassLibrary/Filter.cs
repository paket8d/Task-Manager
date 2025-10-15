using System;
namespace ClassLibrary
{
    /// <summary>
    /// Класс, объект которого занимается фильтрацией элементов
    /// </summary>
    public class Filter
    {
        /// <summary>
        /// Значение статуса, по которому фильтруем
        /// </summary>
        public string? StatusValue { get; init; }

        /// <summary>
        /// Значение приоритета, по которому фильтруем
        /// </summary>
        public string? PriorityValue { get; init; }

        public Filter(string? statusValue, string? priorityValue)
        {
            StatusValue = statusValue;
            PriorityValue = priorityValue;
        }
        public override string ToString()
        {
            return $"Статус: {StatusValue ?? "No status"}, Приоритет: {PriorityValue ?? "No priority"}";
        }
    }
}
