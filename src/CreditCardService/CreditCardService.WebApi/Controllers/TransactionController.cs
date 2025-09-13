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
    public class TransactionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TransactionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<TransactionResponseDto>> GetAll()
            => await _mediator.Send(new GetAllTransactionsQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionResponseDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetTransactionByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TransactionResponseDto>> Create(TransactionRequestDto dto)
        {
            var result = await _mediator.Send(new CreateTransactionCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.TransactionId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TransactionRequestDto dto)
        {
            await _mediator.Send(new UpdateTransactionCommand(id, dto));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteTransactionCommand(id));
            return NoContent();
        }
    }
}
