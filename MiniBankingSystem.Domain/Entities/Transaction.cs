namespace MiniBankingSystem.Domain.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string Type { get; set; } // Deposit, Withdraw, Transfer
        public decimal Amount { get; set; }
        public string Reference { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Account Account { get; set; }
    }
}
