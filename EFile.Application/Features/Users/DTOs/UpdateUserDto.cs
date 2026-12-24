using System.ComponentModel.DataAnnotations;

namespace EFile.Application.Features.Users.DTOs
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public Guid RoleId { get; set; }

        [Required]
        public Guid TeamId { get; set; }

        public bool IsActive { get; set; }
                        
    }
}
