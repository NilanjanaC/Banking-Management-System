namespace CreditCardService.Domain.DTOs.Responses
{
    public class CardHolderResponseDto
    {
        public int CardHolderId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}