using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;

namespace CreditCardService.WebApi.Commands
{
    public record CreateTransactionCommand(TransactionRequestDto Dto) : IRequest<TransactionResponseDto>;
    public record UpdateTransactionCommand(int Id, TransactionRequestDto Dto) : IRequest;
    public record DeleteTransactionCommand(int Id) : IRequest;

    public class CreateTransactionCommandHandler : IRequestHandler<CreateTransactionCommand, TransactionResponseDto>
    {
        private readonly ITransactionService _service;
        public CreateTransactionCommandHandler(ITransactionService service) { _service = service; }
        public async Task<TransactionResponseDto> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
            => await _service.CreateAsync(request.Dto);
    }
    public class UpdateTransactionCommandHandler : IRequestHandler<UpdateTransactionCommand, Unit>
    {
        private readonly ITransactionService _service;
        public UpdateTransactionCommandHandler(ITransactionService service) { _service = service; }
        public async Task<Unit> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Dto);
            return Unit.Value;
        }
    }
    public class DeleteTransactionCommandHandler : IRequestHandler<DeleteTransactionCommand, Unit>
    {
        private readonly ITransactionService _service;
        public DeleteTransactionCommandHandler(ITransactionService service) { _service = service; }
        public async Task<Unit> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
