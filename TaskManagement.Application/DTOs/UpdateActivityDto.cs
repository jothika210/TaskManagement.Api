namespace TaskManagement.Application.DTOs
{
    public class UpdateActivityDto
    {
        public int? Id { get; set; }   
        public DateTime ActivityDate { get; set; }
        public string DoneBy { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
