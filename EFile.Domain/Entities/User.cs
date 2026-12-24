using EFile.Domain.Common;

namespace EFile.Domain.Entities
{
    public class User : AuditableEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash {  get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Foreign Keys
        public Guid RoleId { get; set; }
        public Guid TeamId { get; set; }

        // Navigation Properties
        public Role? Role { get; set; }
        public Team? Team { get; set; }

    }
}
