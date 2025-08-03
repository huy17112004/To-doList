namespace Task.DTOs
{
    public class ScheduleResponeDTO
    {
        public int TaskId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime? Date { get; set; }
    }
}
