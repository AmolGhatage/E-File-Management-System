using System.ComponentModel.DataAnnotations;

namespace EFile.Application.Features.Roles.DTOs
{
    public class CreateRoleDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string Description {  get; set; } = string.Empty; 
    }
}
