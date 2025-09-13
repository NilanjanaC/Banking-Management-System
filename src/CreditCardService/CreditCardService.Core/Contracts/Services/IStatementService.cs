using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CreditCardService.Core.Contracts.Services
{
    public interface IStatementService
    {
        Task<StatementResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<StatementResponseDto>> GetAllAsync();
        Task<StatementResponseDto> CreateAsync(StatementRequestDto dto);
        Task UpdateAsync(int id, StatementRequestDto dto);
        Task DeleteAsync(int id);
    }
}
