using GymManagementSystem.DAL.Models.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public HealthRecord HealthRecord { get; set; }

        public ICollection<Membership> Memberships { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
