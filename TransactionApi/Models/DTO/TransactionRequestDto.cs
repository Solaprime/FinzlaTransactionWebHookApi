namespace TransactionApi.Models.DTO
{
    public class TransactionRequestDto
    {
        public string TransactionId { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
