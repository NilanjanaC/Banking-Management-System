namespace CreditCardService.Domain.DTOs.Responses
{
    public class CreditCardAccountResponseDto
    {
        public int AccountId { get; set; }
        public int CardHolderId { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public decimal CreditLimit { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal AnnualPercentageRate { get; set; }
    }
}