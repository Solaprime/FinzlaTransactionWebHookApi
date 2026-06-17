namespace TransactionApi.Entities
{
    public class Transaction : BaseEntity
    {

        public string ExternalTransactionId { get; set; } = null!;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = null!;

        public string Status { get; set; } = null!;

    }
}
