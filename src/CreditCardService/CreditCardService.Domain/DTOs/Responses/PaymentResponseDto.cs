namespace CreditCardService.Domain.DTOs.Responses
{
    public class PaymentResponseDto
    {
        public int PaymentId { get; set; }
        public int AccountId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}