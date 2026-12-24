namespace EFile.Application.Features.Teams.DTOs
{
    public class TeamDto
    {
        public Guid Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}