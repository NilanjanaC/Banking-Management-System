namespace CreditCardService.Domain.DTOs.Requests
{
    public class StatementRequestDto
    {
        public int AccountId { get; set; }
        public DateTime BillingCycleStartDate { get; set; }
        public DateTime BillingCycleEndDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal MinimumPaymentDue { get; set; }
        public decimal TotalAmountDue { get; set; }
        public decimal PreviousBalance { get; set; }
    }
}