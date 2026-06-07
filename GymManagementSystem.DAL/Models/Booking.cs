using GymManagementSystem.DAL.Models.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class Booking : BaseEntity
    {

        public bool IsAttend { get; set; }
        public Session Session { get; set; }
        public int SessionId { get; set; }
        public Member Member { get; set; }
        public int MemberId { get; set; }
    }
}
