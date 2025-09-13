using System.Collections.Generic;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;
using CreditCardService.Core.Contracts.Services;
using System.Threading;
using System.Threading.Tasks;

namespace CreditCardService.WebApi.Queries
{
    public record GetCardHolderByIdQuery(int Id) : IRequest<CardHolderResponseDto>;
    public record GetAllCardHoldersQuery() : IRequest<IEnumerable<CardHolderResponseDto>>;

    public class GetCardHolderByIdQueryHandler : IRequestHandler<GetCardHolderByIdQuery, CardHolderResponseDto>
    {
        private readonly ICardHolderService _service;
        public GetCardHolderByIdQueryHandler(ICardHolderService service)
        {
            _service = service;
        }
        public async Task<CardHolderResponseDto> Handle(GetCardHolderByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }

    public class GetAllCardHoldersQueryHandler : IRequestHandler<GetAllCardHoldersQuery, IEnumerable<CardHolderResponseDto>>
    {
        private readonly ICardHolderService _service;
        public GetAllCardHoldersQueryHandler(ICardHolderService service)
        {
            _service = service;
        }
        public async Task<IEnumerable<CardHolderResponseDto>> Handle(GetAllCardHoldersQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetAllAsync();
        }
    }
}
