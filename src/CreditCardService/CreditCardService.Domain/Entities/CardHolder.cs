using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardService.Domain.Entities
{
    /// <summary>
    /// Represents a credit card holder.
    /// </summary>
    public class CardHolder
    {
        /// <summary>
        /// The unique identifier for the card holder.
        /// </summary>
        public int CardHolderId { get; set; }

        /// <summary>
        /// The first name of the card holder.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// The last name of the card holder.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// The email address of the card holder.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// The full address of the card holder.
        /// </summary>
        public string Address { get; set; } = string.Empty;

        // Navigation property for the one-to-many relationship with CreditCardAccount
        public ICollection<CreditCardAccount> CreditCardAccounts { get; set; } = new List<CreditCardAccount>();
    }

}
