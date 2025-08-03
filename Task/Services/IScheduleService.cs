using Task.DTOs;

namespace Task.Services
{
    public interface IScheduleService
    {
        //IEnumerable<TaskScheduleRequestDTO> GetAllSchedules();
        IEnumerable<TaskScheduleRequestDTO> GetSchedulesByDate(DateTime? date);
        TaskScheduleRequestDTO AddSchedule(ScheduleResponeDTO scheduleResponeDTO);

        TaskScheduleRequestDTO UpdateSchedule(ScheduleUpdateDTO scheduleUpdateDTO);
        TaskScheduleRequestDTO DeleteSchedule(int id);
    }
}
