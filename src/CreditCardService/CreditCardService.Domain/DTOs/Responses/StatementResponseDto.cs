namespace CreditCardService.Domain.DTOs.Responses
{
    public class StatementResponseDto
    {
        public int StatementId { get; set; }
        public int AccountId { get; set; }
        public DateTime BillingCycleStartDate { get; set; }
        public DateTime BillingCycleEndDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal MinimumPaymentDue { get; set; }
        public decimal TotalAmountDue { get; set; }
        public decimal PreviousBalance { get; set; }
    }
}