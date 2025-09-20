using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Enums;


namespace TaskManagement.Application.Dtos
{
    public class UpdateTaskDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string TaskName { get; set; } = null!;

        public List<string> Tags { get; set; } = new();

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public string Color { get; set; } = null!;

        [Required]
        public string AssignedTo { get; set; } = null!;

        [Required]
        public TaskState Status { get; set; } = TaskState.PENDING;


    }
}
