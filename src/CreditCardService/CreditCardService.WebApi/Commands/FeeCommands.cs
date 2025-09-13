using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;

namespace CreditCardService.WebApi.Commands
{
    public record CreateFeeCommand(FeeRequestDto Dto) : IRequest<FeeResponseDto>;
    public record UpdateFeeCommand(int Id, FeeRequestDto Dto) : IRequest;
    public record DeleteFeeCommand(int Id) : IRequest;

    public class CreateFeeCommandHandler(IFeeService service) : IRequestHandler<CreateFeeCommand, FeeResponseDto>
    {
        private readonly IFeeService _service = service;

        public async Task<FeeResponseDto> Handle(CreateFeeCommand request, CancellationToken cancellationToken)
            => await _service.CreateAsync(request.Dto);
    }
    public class UpdateFeeCommandHandler(IFeeService service) : IRequestHandler<UpdateFeeCommand, Unit>
    {
        private readonly IFeeService _service = service;

        public async Task<Unit> Handle(UpdateFeeCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Dto);
            return Unit.Value;
        }
    }
    public class DeleteFeeCommandHandler(IFeeService service) : IRequestHandler<DeleteFeeCommand, Unit>
    {
        private readonly IFeeService _service = service;

        public async Task<Unit> Handle(DeleteFeeCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
