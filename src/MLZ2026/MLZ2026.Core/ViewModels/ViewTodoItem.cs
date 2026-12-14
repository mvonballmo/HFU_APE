using System.ComponentModel.DataAnnotations;
using MLZ2026.Core.Models;

namespace MLZ2026.Core.ViewModels;

public class ViewTodoItem
{
    public static ViewTodoItem FromDatabaseTodoItem(TodoItem todoItem)
    {
        return new ViewTodoItem
        {
            Title = todoItem.Title,
        };
    }

    public static TodoItem ToDatabaseTodoItem(ViewTodoItem todoItem)
    {
        return new TodoItem
        {
            Title = todoItem.Title,
        };
    }

    [Required]
    [MaxLength(50)]
    public string Title { get; set; } = "";

    public DateTime DueDate { get; set; } = DateTime.Now;
    
    public override string ToString() => Title;
}