namespace CreditCardService.Domain.DTOs.Requests
{
    public class PaymentRequestDto
    {
        public int AccountId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}