using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskEntity>> AddTasksAsync(IEnumerable<TaskEntity> tasks);
        Task<TaskEntity?> GetByIdAsync(int id);
        Task<IEnumerable<TaskEntity>> GetAllAsync();
        Task UpdateAsync(TaskEntity task);
        Task DeleteAsync(int id);
        Task AddActivitiesAsync(int taskId, IEnumerable<ActivityTask> activities);
    }
}
