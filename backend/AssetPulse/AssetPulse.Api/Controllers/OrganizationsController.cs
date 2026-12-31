using AssetPulse.Api.Contracts.Organizations;
using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Organizations.Commands.CreateOrganization;
using AssetPulse.Application.Organizations.Commands.UpdateOrganization;
using AssetPulse.Application.Organizations.Dtos;
using AssetPulse.Application.Organizations.Queries.GetOrganizationById;
using AssetPulse.Application.Organizations.Queries.GetOrganizations;
using Microsoft.AspNetCore.Mvc;

namespace AssetPulse.Api.Controllers;

[ApiController]
[Route("api/organizations")]
public sealed class OrganizationsController(
    ICqrsDispatcher dispatcher) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateOrganizationResponse), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<CreateOrganizationResponse>> Create(
        [FromBody] CreateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        var id = await dispatcher.SendAsync(
            new CreateOrganizationCommand(request.Name),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new CreateOrganizationResponse(id));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(
            new UpdateOrganizationCommand(id, request.Name),
            cancellationToken);

        return NoContent();
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrganizationDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<OrganizationDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.QueryAsync(
            new GetOrganizationByIdQuery(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrganizationDto>), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<IReadOnlyList<OrganizationDto>>> GetAll(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.QueryAsync(
            new GetOrganizationsQuery(skip, take),
            cancellationToken);

        return Ok(result);
    }
}