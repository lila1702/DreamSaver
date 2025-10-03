namespace DreamSaver.Core.Entities
{
    public class Family : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public bool Active { get; set; }
        
        // Navigation Properties
        public ICollection<User> Members { get; set; } = new List<User>();
    }
}
