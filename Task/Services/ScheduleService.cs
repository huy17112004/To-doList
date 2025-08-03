using Task.DTOs;
using Task.Models;
using Task.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;
        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public IEnumerable<TaskScheduleRequestDTO> GetSchedulesByDate(DateTime? date)
        {
            IEnumerable<TaskSchedule> schedules = date == null
                ? _scheduleRepository.GetGeneralSchedules()
                : _scheduleRepository.GetSchedulesByDate(date.Value);
            return schedules.Select(s => new TaskScheduleRequestDTO(s));
        }

        public TaskScheduleRequestDTO AddSchedule(ScheduleResponeDTO scheduleResponeDTO)
        {

            if (scheduleResponeDTO.StartTime >= scheduleResponeDTO.EndTime)
            {
                throw new InvalidOperationException("Start time must be earlier than end time.");
            }
            IEnumerable<TaskSchedule> schedules = scheduleResponeDTO.Date == null
                ? _scheduleRepository.GetGeneralSchedules()
                : _scheduleRepository.GetSchedulesByDate(scheduleResponeDTO.Date.Value);

            if (IsTimeConflict(scheduleResponeDTO.StartTime, scheduleResponeDTO.EndTime, schedules))
            {
                throw new InvalidOperationException("Schedule conflicts with an existing task.");
            }

            var schedule = _scheduleRepository.AddSchedule(new TaskSchedule
            {
                TaskItemId = scheduleResponeDTO.TaskId,
                StartTime = scheduleResponeDTO.StartTime,
                EndTime = scheduleResponeDTO.EndTime,
                Date = scheduleResponeDTO.Date
            });
            return new TaskScheduleRequestDTO(schedule);
        }

        public TaskScheduleRequestDTO UpdateSchedule(ScheduleUpdateDTO scheduleUpdateDTO)
        {
            var existingSchedule = _scheduleRepository.GetScheduleById(scheduleUpdateDTO.ScheduleId);
            if (existingSchedule == null)
            {
                throw new InvalidOperationException("Schedule not found.");
            }
            if (scheduleUpdateDTO.StartTime >= scheduleUpdateDTO.EndTime)
            {
                throw new InvalidOperationException("Start time must be earlier than end time.");
            }
            IEnumerable<TaskSchedule> schedules = existingSchedule.Date == null
                ? _scheduleRepository.GetGeneralSchedules()
                : _scheduleRepository.GetSchedulesByDate(existingSchedule.Date.Value);
            if (IsTimeConflict(scheduleUpdateDTO.StartTime, scheduleUpdateDTO.EndTime, schedules))
            {
                throw new InvalidOperationException("Schedule conflicts with an existing task.");
            }
            existingSchedule.StartTime = scheduleUpdateDTO.StartTime;
            existingSchedule.EndTime = scheduleUpdateDTO.EndTime;
            var updatedSchedule = _scheduleRepository.UpdateSchedule(existingSchedule);
            return new TaskScheduleRequestDTO(updatedSchedule);
        }

        public TaskScheduleRequestDTO DeleteSchedule(int id)
        {
            var schedule = _scheduleRepository.DeleteSchedule(id);
            if (schedule == null)
            {
                throw new InvalidOperationException("Schedule not found.");
            }
            return new TaskScheduleRequestDTO(schedule);
        }

        private bool IsTimeConflict(TimeSpan startTime, TimeSpan endTime, IEnumerable<TaskSchedule> schedules)
        {
            return schedules.Any(s => !(startTime >= s.EndTime || endTime <= s.StartTime));
        }
    }
}
