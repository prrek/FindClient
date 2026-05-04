using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Data;
using Microsoft.EntityFrameworkCore;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db) => _db = db;

    // GET /api/Tasks — только активные задачи
    [HttpGet]
    public async Task<IActionResult> GetTasks([FromQuery] string? state, [FromQuery] string? search, [FromQuery] string? sort)
    {
        var username = User.Identity?.Name;
        var query = _db.Tasks.Where(t => t.Owner == username && !t.IsDeleted).AsQueryable();

        if (!string.IsNullOrEmpty(state) && Enum.TryParse<TaskState>(state, true, out var s))
            query = query.Where(t => t.State == s);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(t => t.Title.Contains(search));

        query = sort?.ToUpper() switch
        {
            "DATE_DESC" => query.OrderByDescending(t => t.PlannedStart),
            "DATE_ASC" => query.OrderBy(t => t.PlannedStart),
            "PRIORITY_HIGH" => query.OrderByDescending(t => t.Priority).ThenByDescending(t => t.PlannedStart),
            _ => query
        };

        return Ok(await query.ToListAsync());
    }

    // GET /api/Tasks/trashed — корзина
    [HttpGet("trashed")]
    public async Task<IActionResult> GetTrashedTasks()
    {
        var username = User.Identity?.Name;
        var tasks = await _db.Tasks.Where(t => t.Owner == username && t.IsDeleted).ToListAsync();
        return Ok(tasks);
    }

    // POST /api/Tasks — создание
    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] TaskDto task)
    {
        var username = User.Identity?.Name;
        task.Id = Guid.NewGuid().ToString();
        task.Owner = username;
        task.IsDeleted = false;
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, task);
    }

    // PUT /api/Tasks/{id} — редактирование
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(string id, [FromBody] TaskDto updated)
    {
        var username = User.Identity?.Name;
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.Owner == username);
        if (task == null) return NotFound();

        task.Title = updated.Title;
        task.Description = updated.Description;
        task.Priority = updated.Priority;
        task.PlannedStart = updated.PlannedStart;
        task.State = updated.State;
        
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/Tasks/{id} — мягкое удаление
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(string id)
    {
        var username = User.Identity?.Name;
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.Owner == username);
        if (task == null) return NotFound();

        task.IsDeleted = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // POST /api/Tasks/{id}/restore — восстановление
    [HttpPost("{id}/restore")]
    public async Task<IActionResult> RestoreTask(string id)
    {
        var username = User.Identity?.Name;
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.Owner == username);
        if (task == null) return NotFound();

        task.IsDeleted = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
