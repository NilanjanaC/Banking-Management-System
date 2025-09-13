namespace CreditCardService.Domain.DTOs.Responses
{
    public class TransactionResponseDto
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public string MerchantName { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}