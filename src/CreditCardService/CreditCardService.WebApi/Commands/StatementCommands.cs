using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;

namespace CreditCardService.WebApi.Commands
{
    public record CreateStatementCommand(StatementRequestDto Dto) : IRequest<StatementResponseDto>;
    public record UpdateStatementCommand(int Id, StatementRequestDto Dto) : IRequest;
    public record DeleteStatementCommand(int Id) : IRequest;

    public class CreateStatementCommandHandler : IRequestHandler<CreateStatementCommand, StatementResponseDto>
    {
        private readonly IStatementService _service;
        public CreateStatementCommandHandler(IStatementService service) { _service = service; }
        public async Task<StatementResponseDto> Handle(CreateStatementCommand request, CancellationToken cancellationToken)
            => await _service.CreateAsync(request.Dto);
    }
    public class UpdateStatementCommandHandler : IRequestHandler<UpdateStatementCommand, Unit>
    {
        private readonly IStatementService _service;
        public UpdateStatementCommandHandler(IStatementService service) { _service = service; }
        public async Task<Unit> Handle(UpdateStatementCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Dto);
            return Unit.Value;
        }
    }
    public class DeleteStatementCommandHandler : IRequestHandler<DeleteStatementCommand, Unit>
    {
        private readonly IStatementService _service;
        public DeleteStatementCommandHandler(IStatementService service) { _service = service; }
        public async Task<Unit> Handle(DeleteStatementCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
