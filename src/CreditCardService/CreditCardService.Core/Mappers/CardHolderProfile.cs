using AutoMapper;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Core.Mappers
{
    public class CardHolderProfile : Profile
    {
        public CardHolderProfile()
        {
            CreateMap<CardHolder, CardHolderResponseDto>().ReverseMap();
            CreateMap<CardHolderRequestDto, CardHolder>();
        }
    }
}
