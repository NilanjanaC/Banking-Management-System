using System.Collections.Generic;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;
using CreditCardService.Core.Contracts.Services;

namespace CreditCardService.WebApi.Queries
{
    public record GetTransactionByIdQuery(int Id) : IRequest<TransactionResponseDto>;
    public record GetAllTransactionsQuery() : IRequest<IEnumerable<TransactionResponseDto>>;
    public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, TransactionResponseDto>
    {
        private readonly ITransactionService _service;
        public GetTransactionByIdQueryHandler(ITransactionService service) { _service = service; }
        public async Task<TransactionResponseDto> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
            => await _service.GetByIdAsync(request.Id);
    }
    public class GetAllTransactionsQueryHandler : IRequestHandler<GetAllTransactionsQuery, IEnumerable<TransactionResponseDto>>
    {
        private readonly ITransactionService _service;
        public GetAllTransactionsQueryHandler(ITransactionService service) { _service = service; }
        public async Task<IEnumerable<TransactionResponseDto>> Handle(GetAllTransactionsQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
}
