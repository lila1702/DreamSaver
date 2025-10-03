namespace DreamSaver.Core.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty ;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public bool Active { get; set; } = true;

        // Navigation Properties
        public ICollection<Goal> Goals { get; set; } = new List<Goal>();
        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
