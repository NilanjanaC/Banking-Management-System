using System.Collections.Generic;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;
using CreditCardService.Core.Contracts.Services;

namespace CreditCardService.WebApi.Queries
{
    public record GetStatementByIdQuery(int Id) : IRequest<StatementResponseDto>;
    public record GetAllStatementsQuery() : IRequest<IEnumerable<StatementResponseDto>>;
    public class GetStatementByIdQueryHandler : IRequestHandler<GetStatementByIdQuery, StatementResponseDto>
    {
        private readonly IStatementService _service;
        public GetStatementByIdQueryHandler(IStatementService service) { _service = service; }
        public async Task<StatementResponseDto> Handle(GetStatementByIdQuery request, CancellationToken cancellationToken)
            => await _service.GetByIdAsync(request.Id);
    }
    public class GetAllStatementsQueryHandler : IRequestHandler<GetAllStatementsQuery, IEnumerable<StatementResponseDto>>
    {
        private readonly IStatementService _service;
        public GetAllStatementsQueryHandler(IStatementService service) { _service = service; }
        public async Task<IEnumerable<StatementResponseDto>> Handle(GetAllStatementsQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
}
