using EFile.Application.Features.Audits.DTOs;

namespace EFile.Application.Features.Audits.Interfaces
{
    public interface IAuditService
    {
        Task CreateAuditAsync(CreateAuditDto dto);

        Task<List<AuditDto>> GetAllAuditsAsync();

        Task<AuditDto?> GetAuditByIdAsync(Guid id);

        Task UpdateAuditAsync(Guid id, UpdateAuditDto dto);

        Task DeleteAuditAsync(Guid id);
    }
}