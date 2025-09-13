namespace CreditCardService.Domain.DTOs.Requests
{
    public class FeeRequestDto
    {
        public int AccountId { get; set; }
        public string FeeType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime FeeDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}