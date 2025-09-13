using CreditCardService.Core.Contracts.Infra.Persist;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Infra.Persist.Repositories
{
    public class CardHolderRepository : InMemoryRepository<CardHolder>, ICardHolderRepository { }
    public class CreditCardAccountRepository : InMemoryRepository<CreditCardAccount>, ICreditCardAccountRepository { }
    public class TransactionRepository : InMemoryRepository<Transaction>, ITransactionRepository { }
    public class StatementRepository : InMemoryRepository<Statement>, IStatementRepository { }
    public class PaymentRepository : InMemoryRepository<Payment>, IPaymentRepository { }
    public class FeeRepository : InMemoryRepository<Fee>, IFeeRepository { }
}
