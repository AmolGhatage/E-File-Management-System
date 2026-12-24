using EFile.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFile.Domain.Entities
{
    public class Audit : AuditableEntity
    {
        public string AuditName { get; set; } = string.Empty;
        public DateTime AuditDate { get; set; }
        public string Status { get; set; } = "Open";

        // Foreign Keys
        public Guid CustomerId { get; set; }
        public Guid TeamId { get; set; }

        // Navigation Properties
        public Customer? Customer { get; set; }
        public Team? Team { get; set; }
    }
}
