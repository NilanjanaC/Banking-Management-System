using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CreditCardService.Core.Contracts.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<PaymentResponseDto>> GetAllAsync();
        Task<PaymentResponseDto> CreateAsync(PaymentRequestDto dto);
        Task UpdateAsync(int id, PaymentRequestDto dto);
        Task DeleteAsync(int id);
    }
}
