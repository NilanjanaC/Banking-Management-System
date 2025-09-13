using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardService.Domain.Entities
{
    /// <summary>
    /// Represents a monthly billing statement for a credit card account.
    /// </summary>
    public class Statement
    {
        /// <summary>
        /// The unique identifier for the statement.
        /// </summary>
        public int StatementId { get; set; }

        /// <summary>
        /// The unique identifier of the credit card account.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The start date of the billing cycle.
        /// </summary>
        public DateTime BillingCycleStartDate { get; set; }

        /// <summary>
        /// The end date of the billing cycle.
        /// </summary>
        public DateTime BillingCycleEndDate { get; set; }

        /// <summary>
        /// The date the payment is due.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// The minimum payment amount due.
        /// </summary>
        public decimal MinimumPaymentDue { get; set; }

        /// <summary>
        /// The total amount due for the statement.
        /// </summary>
        public decimal TotalAmountDue { get; set; }

        /// <summary>
        /// The balance from the previous statement.
        /// </summary>
        public decimal PreviousBalance { get; set; }

        // Navigation property for the many-to-one relationship with CreditCardAccount
        public CreditCardAccount CreditCardAccount { get; set; } = new CreditCardAccount();
    }

}
