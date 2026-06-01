using MediatR;
using Microsoft.AspNetCore.Mvc;
using MotorcycleRentalManager.Api.Requests;
using MotorcycleRentalManager.Api.Responses;
using MotorcycleRentalManager.Application.Motorcycles.Commands.CreateMotorcycle;
using MotorcycleRentalManager.Application.Motorcycles.Commands.DeleteMotorcycle;
using MotorcycleRentalManager.Application.Motorcycles.Commands.UpdateMotorcyclePlate;
using MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycleById;
using MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycles;

namespace MotorcycleRentalManager.Api.Controllers;

[ApiController]
[Route("motos")]
public class MotorcyclesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMotorcycleRequest request, CancellationToken ct)
    {
        await mediator.Send(new CreateMotorcycleCommand(
            request.Identificador,
            request.Ano,
            request.Modelo,
            request.Placa), ct);

        return Created();
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MotorcycleResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? placa, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMotorcyclesQuery(placa), ct);

        var response = result.Select(m => new MotorcycleResponse(m.Identifier, m.Year, m.Model, m.LicensePlate));
        return Ok(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MotorcycleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMotorcycleByIdQuery(id), ct);

        return Ok(new MotorcycleResponse(result.Identifier, result.Year, result.Model, result.LicensePlate));
    }

    [HttpPut("{id}/placa")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdatePlate(string id, [FromBody] UpdateMotorcyclePlateRequest request, CancellationToken ct)
    {
        var message = await mediator.Send(new UpdateMotorcyclePlateCommand(id, request.Placa), ct);

        return Ok(new MessageResponse(message));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await mediator.Send(new DeleteMotorcycleCommand(id), ct);

        return Ok();
    }
}
