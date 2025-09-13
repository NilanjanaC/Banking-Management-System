using CreditCardService.Domain.Entities;

namespace CreditCardService.Core.Contracts.Infra.Persist
{
    public interface ICardHolderRepository : IRepository<CardHolder> { }
    public interface ICreditCardAccountRepository : IRepository<CreditCardAccount> { }
    public interface ITransactionRepository : IRepository<Transaction> { }
    public interface IStatementRepository : IRepository<Statement> { }
    public interface IPaymentRepository : IRepository<Payment> { }
    public interface IFeeRepository : IRepository<Fee> { }
}
