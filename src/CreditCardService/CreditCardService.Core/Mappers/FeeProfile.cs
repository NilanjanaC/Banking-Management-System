using AutoMapper;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Core.Mappers
{
    public class FeeProfile : Profile
    {
        public FeeProfile()
        {
            CreateMap<Fee, FeeResponseDto>().ReverseMap();
            CreateMap<FeeRequestDto, Fee>();
        }
    }
}
