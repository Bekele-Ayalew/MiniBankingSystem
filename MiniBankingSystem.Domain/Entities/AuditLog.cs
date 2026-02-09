namespace MiniBankingSystem.Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty; // Deposit, Withdraw, Transfer
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string PerformedBy { get; set; } = "SYSTEM"; // or user
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
    }
}
