using Upskill.Api.DataProviders.DTOs;

namespace Upskill.Api.Services.Interfaces
{
    public interface ILeagueRepository
    {
        Task CreateLeague(string name, int userId);
        Task JoinLeague(int userId, string code);
        Task<IEnumerable<LeagueResponseDto>> GetUserLeagues(int userId);
    }
}
