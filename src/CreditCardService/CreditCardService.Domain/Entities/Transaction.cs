using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardService.Domain.Entities
{
    /// <summary>
    /// Represents a financial transaction on a credit card account.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// The unique identifier for the transaction.
        /// </summary>
        public int TransactionId { get; set; }

        /// <summary>
        /// The unique identifier of the credit card account.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The name of the merchant where the transaction occurred.
        /// </summary>
        public string MerchantName { get; set; } = string.Empty;

        /// <summary>
        /// The date and time of the transaction.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// The amount of the transaction.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// The type of transaction (e.g., Purchase, CashAdvance, Refund).
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// The current status of the transaction (e.g., Pending, Posted).
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// A description of the transaction.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        // Navigation property for the many-to-one relationship with CreditCardAccount
        public CreditCardAccount CreditCardAccount { get; set; } = new CreditCardAccount();
    }

}
