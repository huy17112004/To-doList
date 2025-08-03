using Task.Models;

namespace Task.Repositories
{
    public interface IScheduleRepository
    {
        TaskSchedule GetScheduleById(int id);
        IEnumerable<TaskSchedule> GetGeneralSchedules();

        IEnumerable<TaskSchedule> GetSchedulesByDate(DateTime date);
        TaskSchedule AddSchedule(TaskSchedule schedule);
        TaskSchedule UpdateSchedule(TaskSchedule schedule);
        TaskSchedule DeleteSchedule(int id);

    }
}
