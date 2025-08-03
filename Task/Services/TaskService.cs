using Task.DTOs;
using Task.Models;
using Task.Repositories;

namespace Task.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public IEnumerable<TaskItemRequestDTO> GetAllTasks()
        {
            var tasks = _taskRepository.GetAllTasks();
            return tasks.Select(task => new TaskItemRequestDTO(task.Id, task.Title));
        }
        public TaskItem GetTaskById(int id)
        {
            return _taskRepository.GetTaskById(id);
        }
        public TaskItemRequestDTO AddTask(TaskResponeDTO taskDTO)
        {
            var task = new TaskItem
            {
                Title = taskDTO.Title
            };
            _taskRepository.AddTask(task);
            return new TaskItemRequestDTO(task.Id, task.Title);
        }
        public void UpdateTask(TaskItem task)
        {
            _taskRepository.UpdateTask(task);
        }
        public void DeleteTask(int id)
        {
            _taskRepository.DeleteTask(id);
        }
    }
}
