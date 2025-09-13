using AutoMapper;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Core.Mappers
{
    public class StatementProfile : Profile
    {
        public StatementProfile()
        {
            CreateMap<Statement, StatementResponseDto>().ReverseMap();
            CreateMap<StatementRequestDto, Statement>();
        }
    }
}
