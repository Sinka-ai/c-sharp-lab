using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToDoApp.Models;
using ToDoApp.Services;
using System.Collections.Generic;
using System;

namespace ToDoApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly TaskRepository _repository;

        public IndexModel(TaskRepository repository)
        {
            _repository = repository;
        }

        public List<TaskItem> Tasks { get; set; } = new();
        
        [BindProperty(SupportsGet = true)]
        public string Category { get; set; } = "Personal";

        [BindProperty]
        public string NewTaskTitle { get; set; } = "";

        public void OnGet()
        {
            if (string.IsNullOrEmpty(Category)) Category = "Personal";
            Tasks = _repository.GetTasksByCategory(Category);
        }

        public IActionResult OnPostAdd()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                var task = new TaskItem
                {
                    Title = NewTaskTitle,
                    Category = Category,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now
                };
                _repository.AddTask(task);
            }
            return RedirectToPage(new { category = Category });
        }

        public IActionResult OnPostToggle(int id)
        {
            _repository.ToggleTaskStatus(id);
            return RedirectToPage(new { category = Category });
        }

        public IActionResult OnPostDelete(int id)
        {
            _repository.DeleteTask(id);
            return RedirectToPage(new { category = Category });
        }

        public IActionResult OnPostClear()
        {
            _repository.ClearCompleted(Category);
            return RedirectToPage(new { category = Category });
        }
    }
}
