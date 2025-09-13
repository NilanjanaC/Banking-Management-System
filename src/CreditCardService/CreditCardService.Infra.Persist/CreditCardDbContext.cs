using Microsoft.EntityFrameworkCore;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Infra.Persist
{
    public class CreditCardDbContext(DbContextOptions<CreditCardDbContext> options) : DbContext(options)
    {
        public DbSet<CardHolder> CardHolders { get; set; }
        public DbSet<CreditCardAccount> CreditCardAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Statement> Statements { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Fee> Fees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ModelConfig.CardHolderConfig());
            modelBuilder.ApplyConfiguration(new ModelConfig.CreditCardAccountConfig());
            modelBuilder.ApplyConfiguration(new ModelConfig.TransactionConfig());
            modelBuilder.ApplyConfiguration(new ModelConfig.StatementConfig());
            modelBuilder.ApplyConfiguration(new ModelConfig.PaymentConfig());
            modelBuilder.ApplyConfiguration(new ModelConfig.FeeConfig());
        }
    }
}
