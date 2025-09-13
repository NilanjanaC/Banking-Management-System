using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardService.Domain.Entities
{
    /// <summary>
    /// Represents a fee applied to a credit card account.
    /// </summary>
    public class Fee
    {
        /// <summary>
        /// The unique identifier for the fee.
        /// </summary>
        public int FeeId { get; set; }

        /// <summary>
        /// The unique identifier of the credit card account.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The date the fee was applied.
        /// </summary>
        public DateTime FeeDate { get; set; }

        /// <summary>
        /// The amount of the fee.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// The type of fee (e.g., LateFee, AnnualFee).
        /// </summary>
        public string FeeType { get; set; } = string.Empty;

        /// <summary>
        /// A description of the fee.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        // Navigation property for the many-to-one relationship with CreditCardAccount
        public CreditCardAccount CreditCardAccount { get; set; } = new CreditCardAccount();
    }

}
