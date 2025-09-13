using AutoMapper;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Core.Mappers
{
    public class TransactionProfile : Profile
    {
        public TransactionProfile()
        {
            CreateMap<Transaction, TransactionResponseDto>().ReverseMap();
            CreateMap<TransactionRequestDto, Transaction>();
        }
    }
}
