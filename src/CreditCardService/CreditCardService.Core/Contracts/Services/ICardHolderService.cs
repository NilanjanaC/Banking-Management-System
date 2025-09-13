using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CreditCardService.Core.Contracts.Services
{
    public interface ICardHolderService
    {
        Task<CardHolderResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<CardHolderResponseDto>> GetAllAsync();
        Task<CardHolderResponseDto> CreateAsync(CardHolderRequestDto dto);
        Task UpdateAsync(int id, CardHolderRequestDto dto);
        Task DeleteAsync(int id);
    }
}
