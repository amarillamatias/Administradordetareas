using Administrador_de.Models;
using Administrador_de.Services;
using Microsoft.AspNetCore.Mvc;

namespace Administrador_de.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        public TasksController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] TaskPriority? prioridad, [FromQuery] Administrador_de.Models.TaskStatus? estado, [FromQuery] string? orderBy)
        {
            var result = await _service.GetAllAsync(search, prioridad, estado, orderBy);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskItem item)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var created = await _service.AddAsync(item);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TaskItem item)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = await _service.UpdateAsync(id, item);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
