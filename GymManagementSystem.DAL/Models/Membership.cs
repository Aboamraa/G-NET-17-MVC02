using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class Membership : BaseEntity
    {
        public DateTime EndDate { get; set; }
        public Member Member { get; set; }
        public int MemberId { get; set; }
        public Plan Plan { get; set; }
        public int PlanId { get; set; }

        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;
        [NotMapped]
        public string Status => IsActive ? "Active" : "Inactive";
    }
}
