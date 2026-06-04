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



    }
}
