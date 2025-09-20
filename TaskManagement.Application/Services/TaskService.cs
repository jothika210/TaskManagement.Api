using TaskManagement.Application.Dtos;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository; 
        }

        public async Task<IEnumerable<TaskEntity>> CreateTasksAsync(IEnumerable<TaskEntity> tasks)
        {
            var created = await _repository.AddTasksAsync(tasks);
            return created;
        }

        public Task<TaskEntity?> GetTaskAsync(int id) => _repository.GetByIdAsync(id);

        public async Task<bool> UpdateTaskAsync(UpdateTaskDto dto)
        {
            var task = await _repository.GetByIdAsync(dto.Id);
            if (task == null) return false;

            task.TaskName = dto.TaskName;
            task.Tags = dto.Tags;
            task.DueDate = dto.DueDate;
            task.Color = dto.Color;
            task.AssignedTo = dto.AssignedTo;
            task.Status = dto.Status;

            await _repository.UpdateAsync(task);

            return true;
        }

        public async Task<bool> UpdateActivitiesAsync(int taskId, List<UpdateActivityDto> activities)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null) return false;

            foreach (var actDto in activities)
            {
                var existing = task.Activities.FirstOrDefault(a => a.Id == actDto.Id);
                if (existing != null)
                {
                    existing.ActivityDate = actDto.ActivityDate;
                    existing.DoneBy = actDto.DoneBy;
                    existing.Description = actDto.Description;
                }
            }

            await _repository.UpdateAsync(task);
            return true;
        }



        public Task DeleteTaskAsync(int id) => _repository.DeleteAsync(id);

        public async Task<IEnumerable<ReadTaskDto>> SearchAsync(
        string? name,IEnumerable<string>? tags, DateTime? from,DateTime? to,
        IEnumerable<TaskState>? statuses)
        {
            var query = await _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(t => t.TaskName.ToLower().Contains(name.ToLower()));

            if (tags != null && tags.Any())
                query = query.Where(t => t.Tags.Any(tag => tags.Contains(tag)));

            if (from.HasValue)
                query = query.Where(t => t.DueDate >= from.Value);

            if (to.HasValue)
                query = query.Where(t => t.DueDate <= to.Value);

            if (statuses != null && statuses.Any())
                query = query.Where(t => statuses.Contains(t.Status));

            return query.Select(t => new ReadTaskDto
            {
                Id = t.Id,
                TaskName = t.TaskName,
                Tags = t.Tags.ToList(),
                DueDate = t.DueDate,
                Color = t.Color,
                AssignedTo = t.AssignedTo,
                Status = t.Status,
                Activities = t.Activities.Select(a => new ReadActivityDto
                {
                    Id = a.Id,
                    ActivityDate = a.ActivityDate,
                    DoneBy = a.DoneBy,
                    Description = a.Description
                }).ToList()
            });
        }

        public Task AddActivitiesAsync(int taskId, IEnumerable<ActivityTask> activities) => _repository.AddActivitiesAsync(taskId, activities);

        public async Task MarkCompletedAsync(int taskId)
        {
            var t = await _repository.GetByIdAsync(taskId);
            if (t == null) throw new InvalidOperationException("Task not found");
            t.Status = TaskState.COMPLETED;
            await _repository.UpdateAsync(t);
        }
    }
}
