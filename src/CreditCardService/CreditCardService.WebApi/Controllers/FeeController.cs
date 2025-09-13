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
    public class FeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<FeeResponseDto>> GetAll()
            => await _mediator.Send(new GetAllFeesQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<FeeResponseDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetFeeByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<FeeResponseDto>> Create(FeeRequestDto dto)
        {
            var result = await _mediator.Send(new CreateFeeCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.FeeId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FeeRequestDto dto)
        {
            await _mediator.Send(new UpdateFeeCommand(id, dto));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteFeeCommand(id));
            return NoContent();
        }
    }
}
