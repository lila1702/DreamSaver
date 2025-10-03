using DreamSaver.Core.Enums;

namespace DreamSaver.Core.Entities
{
    public class Goal : BaseEntity
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime InitialDate { get; set; }
        public DateTime EndDate { get; set; }
        public GoalStatus Status { get; set; }

        // Navigation Property
        public required User User { get; set; }
    }
}
