using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListAPI.Data;
using ToDoListAPI.Models;

namespace ToDoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task <IActionResult> GetAll()
        {
            var tasks = await _context.Tasks.ToListAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(TodoTask task)
        {
            _context.Tasks.Add(task);

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        // PUT: api/task/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TodoTask task)
        {
            if (id != task.Id)
            {
                return BadRequest();
            }

            _context.Entry(task).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        // DELETE: api/task/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();

            return Ok();
        }

        // CUSTOM ENDPOINT
        // PUT: api/task/complete/1
        [HttpPut("complete/{id}")]
        public async Task<IActionResult> MarkComplete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            task.IsCompleted = true;

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        // CUSTOM ENDPOINT
        // GET: api/task/completed
        [HttpGet("completed")]
        public async Task<IActionResult> GetCompletedTasks()
        {
            var completedTasks = await _context.Tasks
                .Where(x => x.IsCompleted == true)
                .ToListAsync();

            return Ok(completedTasks);
        }
    }
}
    
