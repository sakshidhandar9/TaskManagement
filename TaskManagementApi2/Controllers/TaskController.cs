using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApi2.Models;
using TaskManagementApi2.Models.Data;

namespace TaskManagementApi2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TaskController(ApplicationDbContext context)
        {
            _context = context;

            if (!_context.TaskItems.Any())
            {
                _context.TaskItems.AddRange(
                    new TaskItem { Title = "Task 1", Description = "First Task", Status = "ToDo", AssignedTo = "User1" },
                    new TaskItem { Title = "Task 2", Description = "Second Task", Status = "InProgress", AssignedTo = "User2" }
                );
                _context.SaveChanges();
            }
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAll() => _context.TaskItems.ToList();

        [HttpGet("{id}")]
        public ActionResult<TaskItem> Get(int id)
        {
            var task = _context.TaskItems.Find(id);
            if (task == null) return NotFound();
            return task;
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            _context.TaskItems.Add(task);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TaskItem updatedTask)
        {
            if (id != updatedTask.Id) return BadRequest();
            var task = _context.TaskItems.Find(id);
            if (task == null) return NotFound();

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;
            task.AssignedTo = updatedTask.AssignedTo;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var task = _context.TaskItems.Find(id);
            if (task == null) return NotFound();
            _context.TaskItems.Remove(task);
            _context.SaveChanges();
            return NoContent();
        }
    }
}


