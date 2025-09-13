using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CreditCardService.Core.Contracts.Services
{
    public interface ITransactionService
    {
        Task<TransactionResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<TransactionResponseDto>> GetAllAsync();
        Task<TransactionResponseDto> CreateAsync(TransactionRequestDto dto);
        Task UpdateAsync(int id, TransactionRequestDto dto);
        Task DeleteAsync(int id);
    }
}
