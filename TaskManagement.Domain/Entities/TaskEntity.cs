using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities
{
    public class TaskEntity
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = null!;
        public List<string> Tags { get; set; } = new();
        public DateTime DueDate { get; set; }
        public string Color { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public TaskState Status { get; set; }= TaskState.PENDING;
        public ICollection<ActivityTask> Activities { get; set; } = new List<ActivityTask>();
    }
}
