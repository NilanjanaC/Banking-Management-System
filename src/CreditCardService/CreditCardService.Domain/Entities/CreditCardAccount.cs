using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardService.Domain.Entities
{
    /// <summary>
    /// Represents a credit card account.
    /// </summary>
    public class CreditCardAccount
    {
        /// <summary>
        /// The unique identifier for the account.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The unique identifier for the cardholder associated with this account.
        /// </summary>
        public int CardHolderId { get; set; }

        /// <summary>
        /// The primary credit card number.
        /// </summary>
        public string CardNumber { get; set; } = string.Empty;

        /// <summary>
        /// The total credit limit for the account.
        /// </summary>
        public decimal CreditLimit { get; set; }

        /// <summary>
        /// The current balance of the account.
        /// </summary>
        public decimal CurrentBalance { get; set; }

        /// <summary>
        /// The date the card was issued.
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        /// The expiration date of the card.
        /// </summary>
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// The current status of the account (e.g., Active, Suspended, Canceled).
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// The annual percentage rate for the account.
        /// </summary>
        public decimal AnnualPercentageRate { get; set; }

        // Navigation property for the many-to-one relationship with CardHolder
        public CardHolder CardHolder { get; set; }  = new CardHolder();

        // Navigation properties for one-to-many relationships
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Statement> Statements { get; set; } = new List<Statement>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
    }
}
