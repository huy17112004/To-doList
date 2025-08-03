using Task.DTOs;
using Task.Models;

namespace Task.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskItemRequestDTO> GetAllTasks();
        TaskItem GetTaskById(int id);
        TaskItemRequestDTO AddTask(TaskResponeDTO task);
        void UpdateTask(TaskItem task);
        void DeleteTask(int id);
    }
}
