using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CreditCardService.Domain.Entities;

namespace CreditCardService.Infra.Persist.ModelConfig
{
    public class CardHolderConfig : IEntityTypeConfiguration<CardHolder>
    {
        public void Configure(EntityTypeBuilder<CardHolder> builder)
        {
            builder.HasKey(x => x.CardHolderId);
            builder.Property(x => x.FirstName).IsRequired();
            builder.Property(x => x.LastName).IsRequired();
            builder.Property(x => x.Email).IsRequired();
            builder.Property(x => x.Address).IsRequired();
            builder.HasMany(x => x.CreditCardAccounts)
                   .WithOne(x => x.CardHolder)
                   .HasForeignKey(x => x.CardHolderId);
        }
    }

    public class CreditCardAccountConfig : IEntityTypeConfiguration<CreditCardAccount>
    {
        public void Configure(EntityTypeBuilder<CreditCardAccount> builder)
        {
            builder.HasKey(x => x.AccountId);
            builder.Property(x => x.CardNumber).IsRequired();
            builder.Property(x => x.CreditLimit).IsRequired();
            builder.Property(x => x.CurrentBalance).IsRequired();
            builder.Property(x => x.IssueDate).IsRequired();
            builder.Property(x => x.ExpiryDate).IsRequired();
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.AnnualPercentageRate).IsRequired();
            builder.HasOne(x => x.CardHolder)
                   .WithMany(x => x.CreditCardAccounts)
                   .HasForeignKey(x => x.CardHolderId);
            builder.HasMany(x => x.Transactions)
                   .WithOne(x => x.CreditCardAccount)
                   .HasForeignKey(x => x.AccountId);
            builder.HasMany(x => x.Statements)
                   .WithOne(x => x.CreditCardAccount)
                   .HasForeignKey(x => x.AccountId);
            builder.HasMany(x => x.Payments)
                   .WithOne(x => x.CreditCardAccount)
                   .HasForeignKey(x => x.AccountId);
            builder.HasMany(x => x.Fees)
                   .WithOne(x => x.CreditCardAccount)
                   .HasForeignKey(x => x.AccountId);
        }
    }

    public class TransactionConfig : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(x => x.TransactionId);
            builder.Property(x => x.MerchantName).IsRequired();
            builder.Property(x => x.TransactionDate).IsRequired();
            builder.Property(x => x.Amount).IsRequired();
            builder.Property(x => x.Type).IsRequired();
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.HasOne(x => x.CreditCardAccount)
                   .WithMany(x => x.Transactions)
                   .HasForeignKey(x => x.AccountId);
        }
    }

    public class StatementConfig : IEntityTypeConfiguration<Statement>
    {
        public void Configure(EntityTypeBuilder<Statement> builder)
        {
            builder.HasKey(x => x.StatementId);
            builder.Property(x => x.BillingCycleStartDate).IsRequired();
            builder.Property(x => x.BillingCycleEndDate).IsRequired();
            builder.Property(x => x.DueDate).IsRequired();
            builder.Property(x => x.MinimumPaymentDue).IsRequired();
            builder.Property(x => x.TotalAmountDue).IsRequired();
            builder.Property(x => x.PreviousBalance).IsRequired();
            builder.HasOne(x => x.CreditCardAccount)
                   .WithMany(x => x.Statements)
                   .HasForeignKey(x => x.AccountId);
        }
    }

    public class PaymentConfig : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(x => x.PaymentId);
            builder.Property(x => x.PaymentDate).IsRequired();
            builder.Property(x => x.Amount).IsRequired();
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.HasOne(x => x.CreditCardAccount)
                   .WithMany(x => x.Payments)
                   .HasForeignKey(x => x.AccountId);
        }
    }

    public class FeeConfig : IEntityTypeConfiguration<Fee>
    {
        public void Configure(EntityTypeBuilder<Fee> builder)
        {
            builder.HasKey(x => x.FeeId);
            builder.Property(x => x.FeeType).IsRequired();
            builder.Property(x => x.Amount).IsRequired();
            builder.Property(x => x.FeeDate).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.HasOne(x => x.CreditCardAccount)
                   .WithMany(x => x.Fees)
                   .HasForeignKey(x => x.AccountId);
        }
    }
}
