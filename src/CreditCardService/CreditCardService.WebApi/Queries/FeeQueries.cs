using System.Collections.Generic;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;
using CreditCardService.Core.Contracts.Services;

namespace CreditCardService.WebApi.Queries
{
    public record GetFeeByIdQuery(int Id) : IRequest<FeeResponseDto>;
    public record GetAllFeesQuery() : IRequest<IEnumerable<FeeResponseDto>>;
    public class GetFeeByIdQueryHandler : IRequestHandler<GetFeeByIdQuery, FeeResponseDto>
    {
        private readonly IFeeService _service;
        public GetFeeByIdQueryHandler(IFeeService service) { _service = service; }
        public async Task<FeeResponseDto> Handle(GetFeeByIdQuery request, CancellationToken cancellationToken)
            => await _service.GetByIdAsync(request.Id);
    }
    public class GetAllFeesQueryHandler : IRequestHandler<GetAllFeesQuery, IEnumerable<FeeResponseDto>>
    {
        private readonly IFeeService _service;
        public GetAllFeesQueryHandler(IFeeService service) { _service = service; }
        public async Task<IEnumerable<FeeResponseDto>> Handle(GetAllFeesQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
}
