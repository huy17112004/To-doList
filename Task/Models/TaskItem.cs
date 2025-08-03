using System.ComponentModel.DataAnnotations;
namespace Task.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        public ICollection<TaskSchedule>? TaskSchedules { get; set; } = new List<TaskSchedule>();
    }
}
