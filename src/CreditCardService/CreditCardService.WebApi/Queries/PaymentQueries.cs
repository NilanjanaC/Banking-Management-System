using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;
using System.Collections.Generic;

namespace CreditCardService.WebApi.Queries
{
    public record GetPaymentByIdQuery(int Id) : IRequest<PaymentResponseDto>;
    public record GetAllPaymentsQuery() : IRequest<IEnumerable<PaymentResponseDto>>;

    public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentResponseDto>
    {
        private readonly IPaymentService _service;
        public GetPaymentByIdQueryHandler(IPaymentService service) { _service = service; }
        public async Task<PaymentResponseDto> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
            => await _service.GetByIdAsync(request.Id);
    }
    public class GetAllPaymentsQueryHandler : IRequestHandler<GetAllPaymentsQuery, IEnumerable<PaymentResponseDto>>
    {
        private readonly IPaymentService _service;
        public GetAllPaymentsQueryHandler(IPaymentService service) { _service = service; }
        public async Task<IEnumerable<PaymentResponseDto>> Handle(GetAllPaymentsQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
}
