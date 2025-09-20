using System;
using System.Collections.Generic;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Dtos
{
    public class ReadTaskDto
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = null!;
        public List<string> Tags { get; set; } = new();
        public DateTime DueDate { get; set; }
        public string Color { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public TaskState Status { get; set; }
        public List<ReadActivityDto> Activities { get; set; } = new();
    }
}
