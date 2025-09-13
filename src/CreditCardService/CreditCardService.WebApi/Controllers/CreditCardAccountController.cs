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
    public class CreditCardAccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CreditCardAccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<CreditCardAccountResponseDto>> GetAll()
            => await _mediator.Send(new GetAllCreditCardAccountsQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<CreditCardAccountResponseDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetCreditCardAccountByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreditCardAccountResponseDto>> Create(CreditCardAccountRequestDto dto)
        {
            var result = await _mediator.Send(new CreateCreditCardAccountCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.AccountId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreditCardAccountRequestDto dto)
        {
            await _mediator.Send(new UpdateCreditCardAccountCommand(id, dto));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteCreditCardAccountCommand(id));
            return NoContent();
        }
    }
}
