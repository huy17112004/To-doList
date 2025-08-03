namespace Task.DTOs
{
    public class ScheduleUpdateDTO
    {
        public int ScheduleId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
