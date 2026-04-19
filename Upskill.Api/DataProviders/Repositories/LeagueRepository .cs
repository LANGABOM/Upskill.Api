using Dapper;
using System.Data;
using Upskill.Api.DataProviders.DTOs;
using Upskill.Api.Infrastructure.Constants;
using Upskill.Api.Infrastructure.Data;
using Upskill.Api.Services.Interfaces;

namespace Upskill.Api.DataProviders.Repositories
{
    public class LeagueRepository 
    {
        private readonly DapperContext _context;
      
        public LeagueRepository(DapperContext context) { 
        
            _context = context;
        }

        public async Task CreateLeague(string name, string code, int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Name", name);
            parameters.Add("Code", code);
            parameters.Add("UserId", userId);

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(StoredProcedures.CreateLeague, parameters, commandType: CommandType.StoredProcedure
);
        }

        public async Task JoinLeague(int userId, string code)
        {
            var parameters = new DynamicParameters();
            parameters.Add("UserId", userId);
            parameters.Add("Code", code);

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(StoredProcedures.JoinLeague, parameters, commandType: CommandType.StoredProcedure);

        }

        public async Task<IEnumerable<LeagueResponseDto>> GetUserLeagues(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("userId", userId);

            using var connection = _context.CreateConnection();

            var results = await connection.QueryAsync<LeagueResponseDto>(StoredProcedures.GetUserLeagues, parameters, commandType: CommandType.StoredProcedure);

            return results;
        }
    }
}
