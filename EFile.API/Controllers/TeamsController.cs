using EFile.Application.Features.Teams.DTOs;
using EFile.Application.Features.Teams.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFile.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamService _teamService;

        public TeamsController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTeams()
        {
            var teams = await _teamService.GetAllTeamsAsync();

            return Ok(teams);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamDto dto)
        {
            await _teamService.CreateTeamAsync(dto);

            return Ok("Team created successfully.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeamById(Guid id)
        {
            var team = await _teamService.GetTeamByIdAsync(id);

            if (team == null)
                return NotFound("Team not found.");

            return Ok(team);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeam(
            Guid id,
            [FromBody] UpdateTeamDto dto)
        {
            await _teamService.UpdateTeamAsync(id, dto);

            return Ok("Team updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(Guid id)
        {
            await _teamService.DeleteTeamAsync(id);

            return Ok("Team deleted successfully.");
        }
    }
}