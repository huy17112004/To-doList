using Microsoft.AspNetCore.Mvc;
using Task.DTOs;
using Task.Services;

namespace Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;
        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet]
        public IActionResult GetSchedules([FromQuery] DateTime? date)
        {
            var filtered = _scheduleService.GetSchedulesByDate(date);
            if (filtered == null || !filtered.Any())
            {
                return NotFound("No schedules found for the specified date.");
            }
            return Ok(filtered);
        }

        [HttpPost]
        public IActionResult AddSchedule([FromBody] ScheduleResponeDTO scheduleResponeDTO)
        {
            if (scheduleResponeDTO == null)
            {
                return BadRequest("Schedule data is null");
            }
            try
            {
                var schedule = _scheduleService.AddSchedule(scheduleResponeDTO);
                return Ok(schedule);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }

        }

        [HttpPut]
        public IActionResult UpdateSchedule([FromBody] ScheduleUpdateDTO scheduleUpdateDTO)
        {
            if (scheduleUpdateDTO == null)
            {
                return BadRequest("Schedule data is null");
            }
            try
            {
                var updatedSchedule = _scheduleService.UpdateSchedule(scheduleUpdateDTO);
                return Ok(updatedSchedule);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSchedule(int id)
        {
            try
            {
                var deletedSchedule = _scheduleService.DeleteSchedule(id);
                return Ok(deletedSchedule);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
