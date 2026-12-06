using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialists Specialists { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
