using MediatR;
using Microsoft.AspNetCore.Mvc;
using MotorcycleRentalManager.Api.Requests;
using MotorcycleRentalManager.Api.Responses;
using MotorcycleRentalManager.Application.Rentals.Commands.CreateRental;
using MotorcycleRentalManager.Application.Rentals.Commands.ReturnMotorcycle;
using MotorcycleRentalManager.Application.Rentals.Queries.GetRentalById;

namespace MotorcycleRentalManager.Api.Controllers;

[ApiController]
[Route("locacao")]
public class LocacaoController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRentalRequest request, CancellationToken ct)
    {
        var identifier = Guid.NewGuid().ToString();

        await mediator.Send(new CreateRentalCommand(
            identifier,
            request.EntregadorId,
            request.MotoId,
            request.Plano), ct);

        return Created();
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RentalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRentalByIdQuery(id), ct);

        return Ok(new RentalResponse(
            result.Identifier,
            result.DailyRate,
            result.DeliveryDriverIdentifier,
            result.MotorcycleIdentifier,
            result.StartDate,
            result.EndDate,
            result.ExpectedEndDate,
            result.ReturnDate));
    }

    [HttpPut("{id}/devolucao")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Return(string id, [FromBody] ReturnMotorcycleRequest request, CancellationToken ct)
    {
        var message = await mediator.Send(
            new ReturnMotorcycleCommand(id, DateOnly.FromDateTime(request.DataDevolucao)), ct);

        return Ok(new MessageResponse(message));
    }
}
