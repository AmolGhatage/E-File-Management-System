using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFile.Application.Features.Users.DTOs
{
    public class UserDto
    {
       public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        public bool IsActive { get; set; }
        public Guid RoleId { get; set; }

        public Guid TeamId { get; set; }
    }
}
