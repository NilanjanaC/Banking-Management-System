using AutoMapper;
using CreditCardService.Core.Contracts.Services;
using CreditCardService.Core.Contracts.Infra.Persist;
using CreditCardService.Domain.DTOs.Requests;
using CreditCardService.Domain.DTOs.Responses;
using CreditCardService.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CreditCardService.Core.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IMapper _mapper;
        public PaymentService(IPaymentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PaymentResponseDto> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException();
            return _mapper.Map<PaymentResponseDto>(entity);
        }

        public async Task<IEnumerable<PaymentResponseDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PaymentResponseDto>>(entities);
        }

        public async Task<PaymentResponseDto> CreateAsync(PaymentRequestDto dto)
        {
            var entity = _mapper.Map<Payment>(dto);
            await _repository.AddAsync(entity);
            return _mapper.Map<PaymentResponseDto>(entity);
        }

        public async Task UpdateAsync(int id, PaymentRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException();
            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
