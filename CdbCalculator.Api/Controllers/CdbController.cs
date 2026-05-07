using CdbCalculator.Api.Contracts.Requests;
using CdbCalculator.Api.Contracts.Responses;
using CdbCalculator.Application.Cdb;
using ApiRoute = CdbCalculator.Api.Routes.ApiRoutes;
using Microsoft.AspNetCore.Mvc;

namespace CdbCalculator.Api.Controllers;

[Route(ApiRoute.Cdb.Base)]
[ApiController]
public sealed class CdbController : ControllerBase
{
    private readonly ICalculateCdbService _calculateCdbService;

    public CdbController(ICalculateCdbService calculateCdbService)
    {
        _calculateCdbService = calculateCdbService;
    }

    [HttpPost(ApiRoute.Cdb.Calculate)]
    [ProducesResponseType<CalculateCdbResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public ActionResult<CalculateCdbResponse> Calculate([FromBody] CalculateCdbRequest request)
    {
        var result = _calculateCdbService.Calculate(new CalculateCdbCommand(request.InitialValue, request.Months));
        var response = new CalculateCdbResponse(result.GrossAmount, result.NetAmount);

        return Ok(response);
    }
}
