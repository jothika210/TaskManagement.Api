using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.Dtos
{
    public class CreateActivityDto
    {
        [Required]
        public DateTime ActivityDate { get; set; }

        [Required]
        public string DoneBy { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;
    }
}
