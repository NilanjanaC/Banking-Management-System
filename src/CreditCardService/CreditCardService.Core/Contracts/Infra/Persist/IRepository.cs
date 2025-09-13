using CreditCardService.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CreditCardService.Core.Contracts.Infra.Persist
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
