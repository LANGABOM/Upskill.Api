using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using Upskill.Api.DataProviders.DTOs;
using Upskill.Api.Services.Implementations;


namespace Upskill.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeagueController : ControllerBase
    {
        private readonly LeagueService _leagueService;

        public LeagueController(LeagueService leagueService)
        {
            _leagueService = leagueService;
        }

      
        [HttpPost("create")]
        public async Task<IActionResult> CreateLeague([FromQuery] string name, [FromQuery] int userId)
        {
            await _leagueService.CreateLeague(name,  userId);

            return Ok(new
            {
                message = "League created successfully"
            });
        }

      
        [HttpPost("join")]
        public async Task<IActionResult> JoinLeague([FromQuery] int userId, [FromQuery]string code)
        {
            await _leagueService.JoinLeague(userId, code);

            return Ok(new
            {
                message = "Successfully joined league"
            });
        }

       
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserLeagues(int userId)
        {
            var leagues = await _leagueService.GetUserLeagues(userId);

            return Ok(leagues);
        }
    }
}
