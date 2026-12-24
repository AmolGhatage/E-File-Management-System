using EFile.Application.Features.Teams.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFile.Application.Features.Teams.Interfaces
{
    public interface ITeamService
    {
        Task CreateTeamAsync(CreateTeamDto dto);

        Task<List<TeamDto>> GetAllTeamsAsync();

        Task<TeamDto?> GetTeamByIdAsync(Guid id);

        Task UpdateTeamAsync(Guid id, UpdateTeamDto dto);

        Task DeleteTeamAsync(Guid id);
    }
}
