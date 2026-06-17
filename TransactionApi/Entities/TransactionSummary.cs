namespace TransactionApi.Entities
{
    public class TransactionSummary : BaseEntity
    {
        public Guid TransactionId { get; set; }

        public decimal Fee { get; set; }

        public decimal NetAmount { get; set; }
    }
}
