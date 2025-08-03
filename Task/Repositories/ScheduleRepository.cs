using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task.Repositories
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly AppDBContext _context;
        public ScheduleRepository(AppDBContext context)
        {
            _context = context;
        }
        
        public TaskSchedule GetScheduleById(int id)
        {
            return _context.TaskSchedules
                .Include(s => s.TaskItem)
                .AsNoTracking()
                .FirstOrDefault(s => s.Id == id);
        }
        public IEnumerable<TaskSchedule> GetGeneralSchedules()
        {
            return _context.TaskSchedules
                .Where(s => s.Date == null)
                .Include(s => s.TaskItem)
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<TaskSchedule> GetSchedulesByDate(DateTime date)
        {
            return _context.TaskSchedules
                .Where(s => s.Date == date.Date)
                .Include(s => s.TaskItem)
                .AsNoTracking()
                .ToList();
        }
        public TaskSchedule AddSchedule(TaskSchedule schedule)
        {
            _context.TaskSchedules.Add(schedule);
            _context.SaveChanges();
            return schedule;
        }

        public TaskSchedule UpdateSchedule(TaskSchedule schedule)
        {
            _context.TaskSchedules.Update(schedule);
            _context.SaveChanges();
            return schedule;
        }
        public TaskSchedule DeleteSchedule(int id)
        {
            var schedule = _context.TaskSchedules.Find(id);
            if (schedule != null)
            {
                _context.TaskSchedules.Remove(schedule);
                _context.SaveChanges();
            }
            return schedule;
        }
    }
}
