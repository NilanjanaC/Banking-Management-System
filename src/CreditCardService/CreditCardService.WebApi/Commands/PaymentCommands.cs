using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;

namespace CreditCardService.WebApi.Commands
{
    public record CreatePaymentCommand(PaymentRequestDto Dto) : IRequest<PaymentResponseDto>;
    public record UpdatePaymentCommand(int Id, PaymentRequestDto Dto) : IRequest;
    public record DeletePaymentCommand(int Id) : IRequest;

    public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, PaymentResponseDto>
    {
        private readonly IPaymentService _service;
        public CreatePaymentCommandHandler(IPaymentService service) { _service = service; }
        public async Task<PaymentResponseDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
            => await _service.CreateAsync(request.Dto);
    }
    public class UpdatePaymentCommandHandler : IRequestHandler<UpdatePaymentCommand, Unit>
    {
        private readonly IPaymentService _service;
        public UpdatePaymentCommandHandler(IPaymentService service) { _service = service; }
        public async Task<Unit> Handle(UpdatePaymentCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Dto);
            return Unit.Value;
        }
    }
    public class DeletePaymentCommandHandler : IRequestHandler<DeletePaymentCommand, Unit>
    {
        private readonly IPaymentService _service;
        public DeletePaymentCommandHandler(IPaymentService service) { _service = service; }
        public async Task<Unit> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
