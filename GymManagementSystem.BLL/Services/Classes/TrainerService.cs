using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModel.Trainers;
using GymManagementSystem.DAL;
using GymManagementSystem.DAL.Models;


namespace GymManagementSystem.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        //private readonly IGenericRepository<Trainer> _trainerRepository;
        //private readonly IGenericRepository<Booking> _bookinRepository;
        //private readonly IGenericRepository<Session> _sessionsRepository;
        //public TrainerService(IGenericRepository<Trainer> trainerRepository, IGenericRepository<Booking> bookingRepository, IGenericRepository<Session> sessionsRepository)
        //{
        //    _trainerRepository = trainerRepository;
        //    _bookinRepository = bookingRepository;
        //    _sessionsRepository = sessionsRepository;
        //}
        private readonly IUnitOfWork _unitOfWork;
        public TrainerService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var AllTrainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct);
            if (AllTrainers == null || AllTrainers.Count == 0)
                return [];
            List<TrainerViewModel> trainerViewModels = new(AllTrainers.Count);
            foreach (var trainer in AllTrainers)
            {
                trainerViewModels.Add(new TrainerViewModel()
                {
                    Id = trainer.Id,
                    Name = trainer.Name,
                    Email = trainer.Email,
                    PhoneNumber = trainer.PhoneNumber,
                    Specialties = trainer.Specialties
                });
            }
            return trainerViewModels;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetails(int id, CancellationToken ct)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null)
                return null;
            return new TrainerDetailsViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                PhoneNumber = trainer.PhoneNumber,
                Specialties = trainer.Specialties,
                BuildingNumber = trainer.Address.BuildingNumber,
                City = trainer.Address.City,
                Street = trainer.Address.Street,
                DateOfBirth = trainer.DateOfBirth.ToString("MM-dd-yyyy")

            };

        }
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct)
        {
            var validData = !await _unitOfWork.GetRepository<Trainer>().AnyAsync(T => T.PhoneNumber == createTrainerViewModel.PhoneNumber || T.Email == createTrainerViewModel.Email, ct);
            if (!validData)
                return false;

            var newTrainer = new Trainer()
            {
                Name = createTrainerViewModel.Name,
                Email = createTrainerViewModel.Email,
                PhoneNumber = createTrainerViewModel.PhoneNumber,
                Gender = createTrainerViewModel.Gender,
                DateOfBirth = createTrainerViewModel.DateOfBirth,
                Specialties = createTrainerViewModel.Specialties,
                Address = new Address()
                {
                    BuildingNumber = createTrainerViewModel.BuildingNumber.ToString(),
                    City = createTrainerViewModel.City,
                    Street = createTrainerViewModel.Street
                }
            };
            _unitOfWork.GetRepository<Trainer>().AddAsync(newTrainer, ct);
            return await _unitOfWork.SaveChanges() > 0;

        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id);
            if (trainer == null)
                return null;
            var trainerToUpdate = new UpdateTrainerViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                PhoneNumber = trainer.PhoneNumber,
                //Specialties = trainer.Specialties.ToString(),
                Specialties = trainer.Specialties,
                BuildingNumber = int.TryParse(trainer.Address.BuildingNumber, out int building) ? building : default,
                City = trainer.Address.City,
                Street = trainer.Address.Street,
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Gender = trainer.Gender.ToString(),
            };
            return trainerToUpdate;

        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct)
        {
            bool isValidEmail = false, isValidPhone = false;

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);

            if (trainer == null)
                return false;



            if (trainer.Email != updateTrainerViewModel.Email)
            {
                isValidEmail = !await _unitOfWork.GetRepository<Trainer>().AnyAsync(M => M.Email == updateTrainerViewModel.Email, ct);
            }
            if (trainer.PhoneNumber != updateTrainerViewModel.PhoneNumber)
            {
                isValidPhone = !await _unitOfWork.GetRepository<Trainer>().AnyAsync(M => M.PhoneNumber == updateTrainerViewModel.PhoneNumber, ct);
            }

            var isNotValidData = await _unitOfWork.GetRepository<Trainer>().AnyAsync(M => M.Email == updateTrainerViewModel.Email || M.PhoneNumber == updateTrainerViewModel.PhoneNumber, ct);

            trainer.Name = updateTrainerViewModel.Name;
            //trainer.DateOfBirth = updateTrainerViewModel.DateOfBirth.ToString();
            trainer.Email = updateTrainerViewModel.Email ?? trainer.Email;
            trainer.PhoneNumber = updateTrainerViewModel.PhoneNumber ?? trainer.PhoneNumber;
            trainer.Specialties = updateTrainerViewModel.Specialties;
            //trainer.Specialties = Enum.Parse<Specialties>(updateTrainerViewModel.Specialties);
            trainer.Address.BuildingNumber = updateTrainerViewModel.BuildingNumber.ToString();
            trainer.Address.City = updateTrainerViewModel.City ?? trainer.Address.City;
            trainer.Address.Street = updateTrainerViewModel.Street ?? trainer.Address.Street;
            _unitOfWork.GetRepository<Trainer>().UpdateAsync(trainer, ct);
            return await _unitOfWork.SaveChanges() > 0;
        }
        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null)
                return false;


            var trainerSessions = await _unitOfWork.GetRepository<Session>().WhereAsync(S => S.TrainerId == trainer.Id && S.StartTime > DateTime.Now);
            var bookings = new List<Booking>();

            if (trainerSessions.Count > 0)
            {
                foreach (var session in trainerSessions)
                {
                    var booking = await _unitOfWork.GetRepository<Booking>().WhereAsync(B => B.SessionId == session.Id);
                    bookings.AddRange(booking);
                }

            }

            _unitOfWork.GetRepository<Booking>().BulkDelete(bookings);
            _unitOfWork.GetRepository<Trainer>().DeleteAsync(trainer);
            return await _unitOfWork.SaveChanges() > 0;

        }


    }
}
