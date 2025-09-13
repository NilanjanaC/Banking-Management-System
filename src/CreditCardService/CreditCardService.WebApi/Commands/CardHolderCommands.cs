using AutoMapper;
using CreditCardService.Core.Contracts.Services;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using MediatR;

namespace CreditCardService.WebApi.Commands
{
    public record CreateCardHolderCommand(CardHolderRequestDto Dto) : IRequest<CardHolderResponseDto>;
    public record UpdateCardHolderCommand(int Id, CardHolderRequestDto Dto) : IRequest;
    public record DeleteCardHolderCommand(int Id) : IRequest;

    public class CreateCardHolderCommandHandler : IRequestHandler<CreateCardHolderCommand, CardHolderResponseDto>
    {
        private readonly ICardHolderService _service;
        public CreateCardHolderCommandHandler(ICardHolderService service)
        {
            _service = service;
        }
        public async Task<CardHolderResponseDto> Handle(CreateCardHolderCommand request, CancellationToken cancellationToken)
        {
            return await _service.CreateAsync(request.Dto);
        }
    }

    public class UpdateCardHolderCommandHandler : IRequestHandler<UpdateCardHolderCommand, Unit>
    {
        private readonly ICardHolderService _service;
        public UpdateCardHolderCommandHandler(ICardHolderService service)
        {
            _service = service;
        }
        public async Task<Unit> Handle(UpdateCardHolderCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Dto);
            return Unit.Value;
        }
    }

    public class DeleteCardHolderCommandHandler : IRequestHandler<DeleteCardHolderCommand, Unit>
    {
        private readonly ICardHolderService _service;
        public DeleteCardHolderCommandHandler(ICardHolderService service)
        {
            _service = service;
        }
        public async Task<Unit> Handle(DeleteCardHolderCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}
