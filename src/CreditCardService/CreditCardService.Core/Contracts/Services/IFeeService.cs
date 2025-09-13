using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CreditCardService.Core.Contracts.Services
{
    public interface IFeeService
    {
        Task<FeeResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<FeeResponseDto>> GetAllAsync();
        Task<FeeResponseDto> CreateAsync(FeeRequestDto dto);
        Task UpdateAsync(int id, FeeRequestDto dto);
        Task DeleteAsync(int id);
    }
}
