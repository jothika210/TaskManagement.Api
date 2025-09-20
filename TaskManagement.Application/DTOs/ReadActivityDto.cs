using System;

namespace TaskManagement.Application.Dtos
{
    public class ReadActivityDto
    {
        public int Id { get; set; }
        public DateTime ActivityDate { get; set; }
        public string DoneBy { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
