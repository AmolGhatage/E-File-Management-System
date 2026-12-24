using EFile.Application.Exceptions;
using EFile.Application.Features.Audits.DTOs;
using EFile.Application.Features.Audits.Interfaces;
using EFile.Application.Interfaces.Repositories;
using EFile.Domain.Entities;

namespace EFile.Application.Features.Audits.Services
{
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAuditAsync(CreateAuditDto dto)
        {
            var existingAudit = await _unitOfWork.Audits
                .FindAsync(x => x.AuditName == dto.AuditName && !x.IsDeleted);

            if (existingAudit.Any())
                throw new ConflictException("Audit already exists");

            var customer = await _unitOfWork.Customers
                .GetByIdAsync(dto.CustomerId);

            if (customer == null || customer.IsDeleted)
                throw new NotFoundException("Customer not found");

            var team = await _unitOfWork.Teams
                .GetByIdAsync(dto.TeamId);

            if (team == null || team.IsDeleted)
                throw new NotFoundException("Team not found");

            var audit = new Audit
            {
                AuditName = dto.AuditName,
                AuditDate = dto.AuditDate,
                Status = dto.Status,
                CustomerId = dto.CustomerId,
                TeamId = dto.TeamId
            };

            await _unitOfWork.Audits.AddAsync(audit);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<AuditDto>> GetAllAuditsAsync()
        {
            var audits = await _unitOfWork.Audits
                .FindAsync(x => !x.IsDeleted);

            return audits.Select(x => new AuditDto
            {
                Id = x.Id,
                AuditName = x.AuditName,
                AuditDate = x.AuditDate,
                Status = x.Status,
                CustomerId = x.CustomerId,
                TeamId = x.TeamId
            }).ToList();
        }

        public async Task<AuditDto?> GetAuditByIdAsync(Guid id)
        {
            var audit = await _unitOfWork.Audits.GetByIdAsync(id);

            if (audit == null || audit.IsDeleted)
                return null;

            return new AuditDto
            {
                Id = audit.Id,
                AuditName = audit.AuditName,
                AuditDate = audit.AuditDate,
                Status = audit.Status,
                CustomerId = audit.CustomerId,
                TeamId = audit.TeamId
            };
        }

        public async Task UpdateAuditAsync(Guid id, UpdateAuditDto dto)
        {
            var audit = await _unitOfWork.Audits.GetByIdAsync(id);

            if (audit == null || audit.IsDeleted)
                throw new NotFoundException("Audit not found");

            var customer = await _unitOfWork.Customers
                .GetByIdAsync(dto.CustomerId);

            if (customer == null || customer.IsDeleted)
                throw new NotFoundException("Customer not found");

            var team = await _unitOfWork.Teams
                .GetByIdAsync(dto.TeamId);

            if (team == null || team.IsDeleted)
                throw new NotFoundException("Team not found");

            audit.AuditName = dto.AuditName;
            audit.AuditDate = dto.AuditDate;
            audit.Status = dto.Status;
            audit.CustomerId = dto.CustomerId;
            audit.TeamId = dto.TeamId;

            _unitOfWork.Audits.Update(audit);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAuditAsync(Guid id)
        {
            var audit = await _unitOfWork.Audits.GetByIdAsync(id);

            if (audit == null || audit.IsDeleted)
                throw new NotFoundException("Audit not found");

            audit.IsDeleted = true;

            _unitOfWork.Audits.Update(audit);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}