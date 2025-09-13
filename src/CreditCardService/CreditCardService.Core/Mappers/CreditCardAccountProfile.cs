using AutoMapper;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Core.Mappers
{
    public class CreditCardAccountProfile : Profile
    {
        public CreditCardAccountProfile()
        {
            CreateMap<CreditCardAccount, CreditCardAccountResponseDto>().ReverseMap();
            CreateMap<CreditCardAccountRequestDto, CreditCardAccount>();
        }
    }
}
