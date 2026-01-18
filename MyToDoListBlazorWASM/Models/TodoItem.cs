namespace MyToDoListBlazorWASM.Models
{
    public class TodoItem
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public bool IsDone { get; set; } = false;
    }
}
