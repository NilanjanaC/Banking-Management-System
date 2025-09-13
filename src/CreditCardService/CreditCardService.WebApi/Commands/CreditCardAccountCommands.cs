using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;

namespace CreditCardService.WebApi.Commands
{
    public record CreateCreditCardAccountCommand(CreditCardAccountRequestDto Dto) : IRequest<CreditCardAccountResponseDto>;
    public record UpdateCreditCardAccountCommand(int Id, CreditCardAccountRequestDto Dto) : IRequest;
    public record DeleteCreditCardAccountCommand(int Id) : IRequest;

    public class CreateCreditCardAccountCommandHandler : IRequestHandler<CreateCreditCardAccountCommand, CreditCardAccountResponseDto>
    {
        private readonly ICreditCardAccountService _service;
        public CreateCreditCardAccountCommandHandler(ICreditCardAccountService service) { _service = service; }
        public async Task<CreditCardAccountResponseDto> Handle(CreateCreditCardAccountCommand request, CancellationToken cancellationToken)
            => await _service.CreateAsync(request.Dto);
    }
    public class UpdateCreditCardAccountCommandHandler : IRequestHandler<UpdateCreditCardAccountCommand, Unit>
    {
        private readonly ICreditCardAccountService _service;
        public UpdateCreditCardAccountCommandHandler(ICreditCardAccountService service) { _service = service; }
        public async Task<Unit> Handle(UpdateCreditCardAccountCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Dto);
            return Unit.Value;
        }
    }
    public class DeleteCreditCardAccountCommandHandler : IRequestHandler<DeleteCreditCardAccountCommand, Unit>
    {
        private readonly ICreditCardAccountService _service;
        public DeleteCreditCardAccountCommandHandler(ICreditCardAccountService service) { _service = service; }
        public async Task<Unit> Handle(DeleteCreditCardAccountCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
