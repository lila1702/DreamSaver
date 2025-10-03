using DreamSaver.Core.Enums;

namespace DreamSaver.Core.Entities
{
    public class Transaction : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FamilyId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Value { get; set; }
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        // Navigation Properties
        public User? User { get; set; }
        public Family? Family { get; set; }
    }
}
