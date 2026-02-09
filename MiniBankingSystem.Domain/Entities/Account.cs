using System.Transactions;

namespace MiniBankingSystem.Domain.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; } // Savings / Current
        public decimal Balance { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Customer Customer { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Invalid amount");

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Invalid amount");

            if (Balance < amount)
                throw new Exception("Insufficient balance");

            Balance -= amount;
        }

    }
}
