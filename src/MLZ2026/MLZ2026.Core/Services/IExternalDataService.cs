using MLZ2026.Core.Model;

namespace MLZ2026.Core.Services;

public interface IExternalDataService
{
    Task<TodoItem[]> GetTodoItems();
}