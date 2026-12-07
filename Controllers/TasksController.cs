using Microsoft.AspNetCore.Mvc;
using TaskManager.Models;
using TaskManager.Repositories;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repository;

        public TasksController(ITaskRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAll(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? search)
        {
            if (status is not null && !Enum.TryParse<Status>(status, ignoreCase: true, out _))
                return ValidationProblem("Недопустимый статус. Возможные: New, InProgress, Done.");

            if (priority is not null && !Enum.TryParse<Priority>(priority, ignoreCase: true, out _))
                return ValidationProblem("Недопустимый приоритет. Возможные: Low, Medium, High.");

            return Ok(_repository.GetAll(status, priority, search));
        }

        [HttpGet("{id:int}")]
        public ActionResult<TaskItem> GetById(int id)
        {
            var task = _repository.GetById(id);
            return task is null ? NotFound() : Ok(task);
        }

        [HttpPost]
        public ActionResult<TaskItem> Create(TaskInput input)
        {
            var created = _repository.Add(input);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, TaskInput input)
            => _repository.Update(id, input) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
            => _repository.Delete(id) ? NoContent() : NotFound();
    }
}
