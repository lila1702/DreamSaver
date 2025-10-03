using DreamSaver.Core.Enums;

namespace DreamSaver.Core.Entities
{
    public class FamilyGoal
    {
        public int FamilyId {  get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime InitialDate { get; set; }
        public DateTime EndDate { get; set; }
        public GoalStatus Status { get; set; }

        // Navigation Properties
        public required Family Family { get; set; }
    }
}
