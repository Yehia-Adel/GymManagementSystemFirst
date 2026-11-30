using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Member : GymUser
    {
        public DateTime JoinDate { get; set; }
        public string Photo { get; set; }
    }
}
    