using System.ComponentModel.DataAnnotations;

namespace EFile.Application.Features.Teams.DTOs
{
    public class CreateTeamDto
    {
        [Required]
        [StringLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
    }
}