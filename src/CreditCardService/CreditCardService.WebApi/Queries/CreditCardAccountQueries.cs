using System.Collections.Generic;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;
using CreditCardService.Core.Contracts.Services;

namespace CreditCardService.WebApi.Queries
{
    public record GetCreditCardAccountByIdQuery(int Id) : IRequest<CreditCardAccountResponseDto>;
    public record GetAllCreditCardAccountsQuery() : IRequest<IEnumerable<CreditCardAccountResponseDto>>;

    public class GetCreditCardAccountByIdQueryHandler : IRequestHandler<GetCreditCardAccountByIdQuery, CreditCardAccountResponseDto>
    {
        private readonly ICreditCardAccountService _service;
        public GetCreditCardAccountByIdQueryHandler(ICreditCardAccountService service) { _service = service; }
        public async Task<CreditCardAccountResponseDto> Handle(GetCreditCardAccountByIdQuery request, CancellationToken cancellationToken)
            => await _service.GetByIdAsync(request.Id);
    }
    public class GetAllCreditCardAccountsQueryHandler : IRequestHandler<GetAllCreditCardAccountsQuery, IEnumerable<CreditCardAccountResponseDto>>
    {
        private readonly ICreditCardAccountService _service;
        public GetAllCreditCardAccountsQueryHandler(ICreditCardAccountService service) { _service = service; }
        public async Task<IEnumerable<CreditCardAccountResponseDto>> Handle(GetAllCreditCardAccountsQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
}
