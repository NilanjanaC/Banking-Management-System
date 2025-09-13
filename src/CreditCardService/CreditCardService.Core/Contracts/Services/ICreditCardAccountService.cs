using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CreditCardService.Core.Contracts.Services
{
    public interface ICreditCardAccountService
    {
        Task<CreditCardAccountResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<CreditCardAccountResponseDto>> GetAllAsync();
        Task<CreditCardAccountResponseDto> CreateAsync(CreditCardAccountRequestDto dto);
        Task UpdateAsync(int id, CreditCardAccountRequestDto dto);
        Task DeleteAsync(int id);
    }
}
