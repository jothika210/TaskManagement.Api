using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TaskManagement.Domain.Entities
{
    public class ActivityTask
    {
        public int Id { get; set; }
        public DateTime ActivityDate { get; set; }
        public string DoneBy { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int TaskEntityId { get; set; }
        public TaskEntity Task { get; set; }
    }
}
