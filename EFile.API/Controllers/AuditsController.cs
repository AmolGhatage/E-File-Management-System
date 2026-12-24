using EFile.Application.Features.Audits.DTOs;
using EFile.Application.Features.Audits.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFile.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Auditor")]
    public class AuditsController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditsController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Auditor")]
        public async Task<IActionResult> GetAllAudits()
        {
            var audits = await _auditService.GetAllAuditsAsync();

            return Ok(audits);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAudit(
            [FromBody] CreateAuditDto dto)
        {
            await _auditService.CreateAuditAsync(dto);

            return Ok("Audit created successfully.");
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Auditor")]
        public async Task<IActionResult> GetAuditById(Guid id)
        {
            var audit = await _auditService.GetAuditByIdAsync(id);

            if (audit == null)
                return NotFound("Audit not found.");

            return Ok(audit);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Auditor")]
        public async Task<IActionResult> UpdateAudit(
            Guid id,
            [FromBody] UpdateAuditDto dto)
        {
            await _auditService.UpdateAuditAsync(id, dto);

            return Ok("Audit updated successfully.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAudit(Guid id)
        {
            await _auditService.DeleteAuditAsync(id);

            return Ok("Audit deleted successfully.");
        }
    }
}