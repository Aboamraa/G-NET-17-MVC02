using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.ViewModel.Trainers
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string BuildingNumber { get; set; }

        public string City { get; set; } = default!;

        public string Street { get; set; } = default!;
        public string DateOfBirth { get; set; }

    }
}
