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
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PaymentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<PaymentResponseDto>> GetAll()
            => await _mediator.Send(new GetAllPaymentsQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentResponseDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetPaymentByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<PaymentResponseDto>> Create(PaymentRequestDto dto)
        {
            var result = await _mediator.Send(new CreatePaymentCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.PaymentId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PaymentRequestDto dto)
        {
            await _mediator.Send(new UpdatePaymentCommand(id, dto));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeletePaymentCommand(id));
            return NoContent();
        }
    }
}
