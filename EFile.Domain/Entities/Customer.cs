using EFile.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFile.Domain.Entities
{
    public class Customer : AuditableEntity
    {
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson {  get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        
        // Navigation property
        public ICollection<Audit> Audits { get; set; } = new List<Audit>();
    }
}
