using System.IdentityModel.Tokens.Jwt;
using FinanceService.Application.DTOs;
using FinanceService.Application.Queries.GetAllCurrencies;
using FinanceService.Application.Queries.GetCurrenciesByUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceService.API.Controllers;

[ApiController]
[Route("api/currencies")]
public class CurrencyController : ControllerBase
{
    private readonly IMediator _mediator;

    public CurrencyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<CurrencyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CurrencyDto>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllCurrenciesQuery());
        return Ok(result);
    }

    [Authorize]
    [HttpGet("my")]
    [ProducesResponseType(typeof(List<CurrencyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CurrencyDto>>> GetByUser()
    {
        var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                  ?? User.FindFirst("sub")?.Value
                  ?? throw new UnauthorizedAccessException();

        var userId = int.Parse(sub);
        var result = await _mediator.Send(new GetCurrenciesByUserQuery(userId));
        return Ok(result);
    }
}
