using CreditCardService.Core.Contracts.Infra.Persist;
using CreditCardService.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CreditCardService.Infra.Persist.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _entities = new();
        public Task<T?> GetByIdAsync(int id) => Task.FromResult(_entities.Find(e => (int)e.GetType().GetProperty("Id")!.GetValue(e, null)! == id));
        public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult<IEnumerable<T>>(_entities);
        public Task AddAsync(T entity) { _entities.Add(entity); return Task.CompletedTask; }
        public Task UpdateAsync(T entity) { return Task.CompletedTask; }
        public Task DeleteAsync(int id) { _entities.RemoveAll(e => (int)e.GetType().GetProperty("Id")!.GetValue(e, null)! == id); return Task.CompletedTask; }
    }
}
