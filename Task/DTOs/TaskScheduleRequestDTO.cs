using Task.Models;

namespace Task.DTOs
{
    public class TaskScheduleRequestDTO
    {
        public int ScheduleId { get; set; }
        public string? Title { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime? Date { get; set; }

        public TaskScheduleRequestDTO(TaskSchedule taskSchedule)
        {            
            ScheduleId = taskSchedule.Id;
            Title = taskSchedule.TaskItem?.Title;
            StartTime = taskSchedule.StartTime;
            EndTime = taskSchedule.EndTime;
            Date = taskSchedule.Date;
        }
    }
}
