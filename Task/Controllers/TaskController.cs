using Microsoft.AspNetCore.Mvc;
using Task.DTOs;
using Task.Services;

namespace Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _service;
        
        public TaskController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAllTasks() => Ok(_service.GetAllTasks());

        [HttpPost]
        public IActionResult AddTask([FromBody] TaskResponeDTO taskDTO)
        {
            if (taskDTO == null)
            {
                return BadRequest("Task data is null");
            }
            var task = _service.AddTask(taskDTO);
            return Ok(task);
        }
    }
}
