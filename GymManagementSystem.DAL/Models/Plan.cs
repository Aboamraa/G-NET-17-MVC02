using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Abstracts;

namespace GymManagementSystem.Models
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Plan> Plans { get; set; }


        public ICollection<Booking> Bookings { get; set; }

    }
}
