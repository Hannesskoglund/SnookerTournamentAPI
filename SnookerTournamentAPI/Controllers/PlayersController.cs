using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;
using SnookerTournamentAPIHannes.Services;

namespace SnookerTournamentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayersController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var players = await _playerService.GetAllAsync();
            return Ok(players);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var player = await _playerService.GetByIdAsync(id);

            if (player is null)
                return NotFound();

            return Ok(player);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Player player)
        {
           var result = await _playerService.CreateAsync(player);
           
            return result.Status switch
            {
                PlayerCreationStatus.Success when result.Player is not null =>
            CreatedAtAction(nameof(GetById), new { id = result.Player.Id }, result.Player),

                PlayerCreationStatus.EmailAlreadyExists =>
                    Conflict(new { message = "A player with this email already exists." }),

                PlayerCreationStatus.InvalidData => BadRequest(),
                PlayerCreationStatus.Error => StatusCode(500),
                _ => StatusCode(500)
            };
        }
    }
}
