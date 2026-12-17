using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Game.DTOs.Game;
using Game.Services;

namespace Game.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class GamesController : ControllerBase
{
    private readonly IGameService _games;

    public GamesController(IGameService games) => _games = games;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<GameDto>> Create()
    {
        var game = await _games.CreateAsync(UserId);
        if (game == null) return Unauthorized("Пользователь не найден или токен устарел");
        return Ok(game);
    }

    [HttpPost("{id:guid}/join")]
    public async Task<ActionResult<GameDto>> Join(Guid id)
    {
        var g = await _games.JoinAsync(id, UserId);
        return g == null ? BadRequest("Cannot join this game") : Ok(g);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameDto>> Get(Guid id)
    {
        var g = await _games.GetAsync(id);
        return g == null ? NotFound() : Ok(g);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<GameDto>>> Active() =>
        Ok(await _games.GetActiveAsync());

    [HttpPost("{id:guid}/move")]
    public async Task<ActionResult<GameDto>> Move(Guid id, MoveDto dto)
    {
        var (game, error) = await _games.MakeMoveAsync(id, UserId, dto.Position);

        if (game == null) return BadRequest(error);
        return Ok(game);
    }
}