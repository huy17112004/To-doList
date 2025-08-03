using Task.Models;

namespace Task.DTOs
{
    public class TaskItemRequestDTO
    {
        public int TaskId { get; set; }
        public string? Title { get; set; }

        public TaskItemRequestDTO(int taskId, string? title)
        {
            TaskId = taskId;
            Title = title;
        }
    }
}
