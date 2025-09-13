using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardService.Domain.Entities
{
    /// <summary>
    /// Represents a payment made to a credit card account.
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// The unique identifier for the payment.
        /// </summary>
        public int PaymentId { get; set; }

        /// <summary>
        /// The unique identifier of the credit card account.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The date the payment was made.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// The amount of the payment.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// The current status of the payment (e.g., Posted, Failed).
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// A description of the payment.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        // Navigation property for the many-to-one relationship with CreditCardAccount
        public CreditCardAccount CreditCardAccount { get; set; } = new CreditCardAccount();
    }

}
