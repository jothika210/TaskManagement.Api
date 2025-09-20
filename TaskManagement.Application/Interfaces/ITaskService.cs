using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using TaskManagement.Application.Dtos;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;


namespace TaskManagement.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskEntity>> CreateTasksAsync(IEnumerable<TaskEntity> tasks);
        Task<TaskEntity?> GetTaskAsync(int id);
        Task<bool> UpdateTaskAsync(UpdateTaskDto dto);
        Task<bool> UpdateActivitiesAsync(int taskId, List<UpdateActivityDto> activities);
        Task DeleteTaskAsync(int id);
        Task<IEnumerable<ReadTaskDto>> SearchAsync(string? name, IEnumerable<string>? tags, DateTime? from, DateTime? to, IEnumerable<TaskState>? statuses);
        Task AddActivitiesAsync(int taskId, IEnumerable<ActivityTask> activities);
        Task MarkCompletedAsync(int taskId);
    }
}
