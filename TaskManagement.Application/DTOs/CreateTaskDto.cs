using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.Dtos
{
    public class CreateTaskDto
    {
        [Required]
        public string TaskName { get; set; } = null!;

        public List<string> Tags { get; set; } = new();

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public string Color { get; set; } = null!;

        [Required]
        public string AssignedTo { get; set; } = null!;
    }
}
