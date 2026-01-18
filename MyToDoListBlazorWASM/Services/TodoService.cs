using MyToDoListBlazorWASM.Interfaces.Services;
using MyToDoListBlazorWASM.Models;

namespace MyToDoListBlazorWASM.Services
{
    public class TodoService : ITodoService
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly string StorageTodosKey = "MyTodoList";

        public TodoService(ILocalStorageService localStorageService)
        {
            _localStorageService = localStorageService;
        }

        public async Task<List<TodoItem>> GetTodoItemListAsync()
        {
            var items = await _localStorageService.GetItemAsync<List<TodoItem>>(StorageTodosKey);
            return items ?? new List<TodoItem>();
        }

        public async Task SaveChangesAsync(List<TodoItem> todos)
        {
            await _localStorageService.SetItemAsync(StorageTodosKey, todos);
        }

        public async Task DeleteTodoItemAsync(string id)
        {
            var items = await _localStorageService.GetItemAsync<List<TodoItem>>(StorageTodosKey);
            var existed = items.FindIndex(item => item.Id == id);
            if (existed == -1)
            {
                throw new Exception("Resorce not found");
            }
            items.RemoveAt(existed);
            await _localStorageService.SetItemAsync(StorageTodosKey, items);
        }
    }
}
