using System.ComponentModel.DataAnnotations;

namespace EFile.Application.Features.Audits.DTOs
{
    public class CreateAuditDto
    {
        [Required]
        [StringLength(100)]
        public string AuditName { get; set; } = string.Empty;

        [Required]
        public DateTime AuditDate { get; set; }

        [Required]
        public string Status { get; set; } = "Open";

        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public Guid TeamId { get; set; }
    }
}