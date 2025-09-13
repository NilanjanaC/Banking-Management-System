using MediatR;
using Microsoft.AspNetCore.Mvc;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.WebApi.Queries;
using CreditCardService.WebApi.Commands;

namespace CreditCardService.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardHolderController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CardHolderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<CardHolderResponseDto>> GetAll()
            => await _mediator.Send(new GetAllCardHoldersQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<CardHolderResponseDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetCardHolderByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CardHolderResponseDto>> Create(CardHolderRequestDto dto)
        {
            var result = await _mediator.Send(new CreateCardHolderCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.CardHolderId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CardHolderRequestDto dto)
        {
            await _mediator.Send(new UpdateCardHolderCommand(id, dto));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteCardHolderCommand(id));
            return NoContent();
        }
    }
}
