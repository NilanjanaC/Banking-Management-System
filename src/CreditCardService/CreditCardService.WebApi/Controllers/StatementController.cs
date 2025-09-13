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
    public class StatementController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StatementController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<StatementResponseDto>> GetAll()
            => await _mediator.Send(new GetAllStatementsQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<StatementResponseDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetStatementByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<StatementResponseDto>> Create(StatementRequestDto dto)
        {
            var result = await _mediator.Send(new CreateStatementCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.StatementId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StatementRequestDto dto)
        {
            await _mediator.Send(new UpdateStatementCommand(id, dto));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteStatementCommand(id));
            return NoContent();
        }
    }
}
