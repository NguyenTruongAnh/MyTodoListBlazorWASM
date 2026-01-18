using MyToDoListBlazorWASM.Models;

namespace MyToDoListBlazorWASM.Interfaces.Services
{
    public interface ITodoService
    {
        Task<List<TodoItem>> GetTodoItemListAsync();
        Task SaveChangesAsync(List<TodoItem> todos);
        Task DeleteTodoItemAsync(string id);
    }
}
