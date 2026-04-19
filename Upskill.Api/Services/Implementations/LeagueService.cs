using Upskill.Api.DataProviders.DTOs;
using Upskill.Api.DataProviders.Repositories;
using Upskill.Api.Services.Interfaces;

namespace Upskill.Api.Services.Implementations
{
    public class LeagueService : ILeagueRepository
    {
        private readonly LeagueRepository _repo;
        private readonly ILogger _logger;


        public LeagueService(LeagueRepository repo, ILogger logger)
        {
            _repo = repo;         
            _logger = logger;

        }

        public async Task CreateLeague(string name, int userId)
        {
          
            ValidateCreateLeague(name);

            var code = CodeGenerator.GenerateLeagueCode();

            
            await _repo.CreateLeague(name, code, userId);
        }

        public async Task JoinLeague(int userId, string code)
        {
            // 🔥 1. Validation
            if (userId <= 0)
                throw new ArgumentException("Invalid user");

            // 🔥 3. Call Repository (SP handles deeper rules)
            await _repo.JoinLeague(userId, code);
        }

        public async Task<IEnumerable<LeagueResponseDto>> GetUserLeagues(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user");

            return await _repo.GetUserLeagues(userId);
        }
        private void ValidateCreateLeague(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("League name is required");

            if (name.Length < 3)
                throw new ArgumentException("League name must be at least 3 characters");

            if (name.Length > 100)
                throw new ArgumentException("League name too long");
        }

    }
}
