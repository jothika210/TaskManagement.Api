using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Dtos;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _service;
    public TaskController(ITaskService service) => _service = service;

    [HttpPost] // add one or more tasks
    public async Task<IActionResult> Create([FromBody] IEnumerable<CreateTaskDto> dtos)
    {
        var entities = dtos.Select(d => new TaskEntity
        {
            TaskName = d.TaskName,
            Tags = d.Tags,
            DueDate = d.DueDate,
            Color = d.Color,
            AssignedTo = d.AssignedTo,
            Status = TaskState.PENDING
        });

        var created = await _service.CreateTasksAsync(entities);
        return Ok(created);
    }

    [HttpPost("{id}/activities")]
    public async Task<IActionResult> AddActivities(int id, [FromBody] IEnumerable<CreateActivityDto> activities)
    {
        var entities = activities.Select(a => new ActivityTask
        {
            ActivityDate = a.ActivityDate,
            DoneBy = a.DoneBy,
            Description = a.Description
        });

        await _service.AddActivitiesAsync(id, entities);

        return NoContent();
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var result = await _service.UpdateTaskAsync(dto);

        return NoContent();
    }

    [HttpPut("{taskId}/activities")]
    public async Task<IActionResult> UpdateActivities(int taskId, [FromBody] List<UpdateActivityDto> dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.UpdateActivitiesAsync(taskId, dto);

        if (!result)
            return NotFound(); 

        return NoContent();
    }



    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteTaskAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        await _service.MarkCompletedAsync(id);
        return NoContent();
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] List<string>? tags,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] List<TaskState>? statuses)
    {
        var result = await _service.SearchAsync(name, tags, from, to, statuses);
        return Ok(result);
    }
}
