namespace EFile.Application.Features.Audits.DTOs
{
    public class AuditDto
    {
        public Guid Id { get; set; }
        public string AuditName { get; set; } = string.Empty;
        public DateTime AuditDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public Guid CustomerId { get; set; }
        public Guid TeamId { get; set; }
    }
}