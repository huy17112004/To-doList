using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.Models;
namespace Task.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDBContext _context;
        public TaskRepository(AppDBContext context)
        {
            _context = context;
        }

        public IEnumerable<TaskItem> GetAllTasks() => _context.TaskItems.ToList();
        public TaskItem GetTaskById(int id) => _context.TaskItems.Find(id);
        public TaskItem AddTask(TaskItem task)
        {
            _context.TaskItems.Add(task);
            _context.SaveChanges();
            return task;
        }

        public void UpdateTask(TaskItem task)
        {
            _context.TaskItems.Update(task);
            _context.SaveChanges();
        }

        public void DeleteTask(int id)
        {
            var task = _context.TaskItems.Find(id);
            if (task != null)
            {
                _context.TaskItems.Remove(task);
                _context.SaveChanges();
            }
        }

    }
}
