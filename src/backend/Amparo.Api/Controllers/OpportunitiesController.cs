using Amparo.Application.Opportunities;
using Microsoft.AspNetCore.Mvc;

namespace Amparo.Api.Controllers;

[ApiController]
[Route("api/opportunities")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class OpportunitiesController(OpportunityService opportunities) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0)
            return Problem(statusCode: 400, title: "Parâmetros inválidos.",
                detail: "Este catálogo não aceita parâmetros de consulta.");
        return Ok(await opportunities.ListAsync(cancellationToken));
    }
}
