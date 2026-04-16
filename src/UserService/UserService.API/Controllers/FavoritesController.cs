using System.IdentityModel.Tokens.Jwt;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Commands.AddFavorite;
using UserService.Application.Commands.RemoveFavorite;
using UserService.Application.Queries.GetFavorites;

namespace UserService.API.Controllers;

[ApiController]
[Route("api/favorites")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IMediator _mediator;

    public FavoritesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private int GetUserId()
    {
        var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                  ?? User.FindFirst("sub")?.Value
                  ?? throw new UnauthorizedAccessException();
        return int.Parse(sub);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<int>>> GetFavorites()
    {
        var result = await _mediator.Send(new GetFavoritesQuery(GetUserId()));
        return Ok(result);
    }

    [HttpPost("{currencyId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> AddFavorite(int currencyId)
    {
        await _mediator.Send(new AddFavoriteCommand(
            UserId: GetUserId(),
            CurrencyId: currencyId));
        return Ok(new { message = "Favorite added" });
    }

    [HttpDelete("{currencyId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> RemoveFavorite(int currencyId)
    {
        await _mediator.Send(new RemoveFavoriteCommand(
            UserId: GetUserId(),
            CurrencyId: currencyId));
        return Ok(new { message = "Favorite removed" });
    }
}
