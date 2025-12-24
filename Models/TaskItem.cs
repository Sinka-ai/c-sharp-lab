using System;

namespace ToDoApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public string Category { get; set; } = "Personal"; // 'Personal' or 'Professional'
        public DateTime CreatedAt { get; set; }
    }
}
