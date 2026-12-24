using EFile.Application.Features.Teams.DTOs;
using EFile.Application.Features.Teams.Interfaces;
using EFile.Application.Exceptions;
using EFile.Application.Interfaces.Repositories;
using EFile.Domain.Entities;

namespace EFile.Application.Features.Teams.Services
{
    public class TeamService : ITeamService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TeamService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateTeamAsync(CreateTeamDto dto)
        {
            var existingTeam = await _unitOfWork.Teams
                .FindAsync(x => x.TeamName == dto.TeamName && !x.IsDeleted);

            if (existingTeam.Any())
                throw new ConflictException("Team already exists");

            var team = new Team
            {
                TeamName = dto.TeamName,
                Description = dto.Description
            };

            await _unitOfWork.Teams.AddAsync(team);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<TeamDto>> GetAllTeamsAsync()
        {
            var teams = await _unitOfWork.Teams
                .FindAsync(x => !x.IsDeleted);

            return teams.Select(x => new TeamDto
            {
                Id = x.Id,
                TeamName = x.TeamName,
                Description = x.Description
            }).ToList();
        }

        public async Task<TeamDto?> GetTeamByIdAsync(Guid id)
        {
            var team = await _unitOfWork.Teams.GetByIdAsync(id);

            if (team == null || team.IsDeleted)
                return null;

            return new TeamDto
            {
                Id = team.Id,
                TeamName = team.TeamName,
                Description = team.Description
            };
        }

        public async Task UpdateTeamAsync(Guid id, UpdateTeamDto dto)
        {
            var team = await _unitOfWork.Teams.GetByIdAsync(id);

            if (team == null || team.IsDeleted)
                throw new NotFoundException("Team not found");

            team.TeamName = dto.TeamName;
            team.Description = dto.Description;

            _unitOfWork.Teams.Update(team);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTeamAsync(Guid id)
        {
            var team = await _unitOfWork.Teams.GetByIdAsync(id);

            if (team == null || team.IsDeleted)
                throw new NotFoundException("Team not found");

            team.IsDeleted = true;

            _unitOfWork.Teams.Update(team);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}