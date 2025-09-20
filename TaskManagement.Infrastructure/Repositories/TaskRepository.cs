using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _dbcontext;
        public TaskRepository(TaskDbContext dbcontext) => _dbcontext = dbcontext;

        public async Task<IEnumerable<TaskEntity>> AddTasksAsync(IEnumerable<TaskEntity> tasks)
        {
            await _dbcontext.Tasks.AddRangeAsync(tasks);
            await _dbcontext.SaveChangesAsync();
            return tasks;
        }

        public async Task<TaskEntity?> GetByIdAsync(int id) =>
            await _dbcontext.Tasks.Include(t => t.Activities).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<TaskEntity>> GetAllAsync()
        {
            return await _dbcontext.Tasks
                .Include(t => t.Activities)
                .ToListAsync();
        }

        public async Task UpdateAsync(TaskEntity task)
        {
            _dbcontext.Tasks.Update(task);
            await _dbcontext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var t = await _dbcontext.Tasks.FindAsync(id);
            if (t != null) { _dbcontext.Tasks.Remove(t); await _dbcontext.SaveChangesAsync(); }
        }

        

        public async Task AddActivitiesAsync(int taskId, IEnumerable<ActivityTask> activities)
        {
            var task = await _dbcontext.Tasks.Include(t => t.Activities).FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null) throw new InvalidOperationException("Task not found");
            foreach (var a in activities) task.Activities.Add(a);
            await _dbcontext.SaveChangesAsync();
        }
    }
}
