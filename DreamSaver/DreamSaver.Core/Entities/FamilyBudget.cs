namespace DreamSaver.Core.Entities
{
    public class FamilyBudget : BaseEntity
    {
        public int FamilyId { get; set; }
        public decimal Value { get; set; }

        // Navigation Properties
        public required Family Family { get; set; }
    }
}
