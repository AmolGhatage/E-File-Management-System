using EFile.Domain.Common;

namespace EFile.Domain.Entities
{
    public class Team : AuditableEntity
    {
        public string TeamName { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty ;
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
