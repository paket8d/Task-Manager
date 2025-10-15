using System;
using System.Collections.Specialized;
using System.Text.Json.Serialization;
namespace ClassLibrary
{
    public class MyTask
    {
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonPropertyName("name")]
        public string? Name { get; set; } = "No name";

        [JsonPropertyName("desc")]
        public string? Desc { get; set; } = "No description";

        [JsonPropertyName("dateOfCreation")]
        public DateOnly DateOfCreation { get; set; } = DateOnly.MinValue;

        [JsonPropertyName("deadline")]
        public DateOnly Deadline { get; set; } = DateOnly.MinValue;

        [JsonPropertyName("status")]
        public string? Status { get; set; } = "No status";

        [JsonPropertyName("priority")]
        public string? Priority { get; set; } = "No priority";

        public override string ToString()
        {
            return $"{Id}:\n" +
                $"{Name}\n" +
                $"{Desc}\n" +
                $"{DateOfCreation.ToString()}\n" +
                $"{Deadline.ToString()}\n" +
                $"{Status}\n" +
                $"{Priority}\n";
        }
    }
}
