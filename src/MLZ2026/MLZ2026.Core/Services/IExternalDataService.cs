using MLZ2026.Core.Models;

namespace MLZ2026.Core.Services;

public interface IExternalDataService
{
    Task<TodoItem[]> GetTodoItems();
}