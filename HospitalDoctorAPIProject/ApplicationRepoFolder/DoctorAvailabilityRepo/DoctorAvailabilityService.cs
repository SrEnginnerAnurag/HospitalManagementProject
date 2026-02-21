using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.DoctorAvailabilityFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo.IServiceFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo
{
    public class DoctorAvailabilityService: IDoctorAvailabilityService
    {
        private readonly HospitalDbContext _hospitalDbContext;
        private readonly IMapper _mapper;
        public DoctorAvailabilityService( HospitalDbContext hospitalDbContext , IMapper mapper)
        {
            _hospitalDbContext = hospitalDbContext;
            _mapper = mapper;
        }

        public async Task<string> AddDrAvailabilityAsync(DoctorAvailabilityCreateDto doctorAvailabilityCreateDto)
        {
            var doctorAvailabilities = await _hospitalDbContext.DoctorAvailabilityTable
           .Where(x => x.DoctorId == doctorAvailabilityCreateDto.DoctorId && x.Day == doctorAvailabilityCreateDto.Day).ToListAsync();

            foreach (var existing in doctorAvailabilities)
            {
                // Morning Overlap
                bool morningStartOverlap = string.Compare(doctorAvailabilityCreateDto.MorningStartTime, existing.MorningEndTime) < 0;
                bool morningEndOverlap = string.Compare(doctorAvailabilityCreateDto.MorningEndTime, existing.MorningStartTime) > 0;

                // Evening Overlap
                bool eveningStartOverlap = string.Compare(doctorAvailabilityCreateDto.EveningStartTime, existing.EveningEndTime) < 0;
                bool eveningEndOverlap = string.Compare(doctorAvailabilityCreateDto.EveningEndTime, existing.EveningStartTime) > 0;

                bool timeOverlap = (morningStartOverlap && morningEndOverlap) || (eveningStartOverlap && eveningEndOverlap);

                if (timeOverlap)
                {
                    return "Doctor already has availability for this time.";
                }
            }

            var NewDoctorAvailability = _mapper.Map<DoctorAvailabilityModel>(doctorAvailabilityCreateDto);
            _hospitalDbContext.DoctorAvailabilityTable.Add(NewDoctorAvailability);
            await _hospitalDbContext.SaveChangesAsync();

            return "Doctor availability added successfully.";
        }

        public async Task<List<DoctorAvailabilityDto>> GETAllDoctorAvailability()
        {
            //  Sabhi doctor availability records fetch karega, saath me doctor ka naam bhi.
            var availabilityList = await _hospitalDbContext.DoctorAvailabilityTable
                .Include(x => x.Doctor)
                .ToListAsync();

            //  Agar record nahi mila to error throw karega.
            if (availabilityList == null || availabilityList.Count == 0)
            {
                throw new Exception("No doctor availability records found.");
            }

            //  Map to DTO and return karega
            var result = availabilityList.Select(x => new DoctorAvailabilityDto
            {
                DrAvailabilityId = x.DrAvailabilityId,
                DoctorId = x.DoctorId,
                DoctorName = x.Doctor?.Name,
                Day = x.Day,
                TimeSlot = $"{x.MorningStartTime:hh\\:mm} - {x.MorningEndTime:hh\\:mm} and {x.EveningStartTime:hh\\:mm} - {x.EveningEndTime:hh\\:mm}"
            }).ToList();

            return result;
        }

        public async Task<List<DoctorAvailabilityDto>> GetDoctorAvailabilityAsync(string id)
        {
            //  Doctor ke sabhi availability slots fetch karega
            var availabilityList = await _hospitalDbContext.DoctorAvailabilityTable.Include(x => x.Doctor)
                .Where(x => x.DoctorId == id)
                .ToListAsync();

            //  Agar record hi nahi mila to error throw karega
            if (availabilityList == null || availabilityList.Count == 0)
            {
                throw new Exception("Doctor availability not found.");
            }

            // Simple DTO return karega
            var result = availabilityList.Select(x => new DoctorAvailabilityDto
            {
                DrAvailabilityId = x.DrAvailabilityId,
                DoctorId = x.DoctorId,
                DoctorName = x.Doctor.Name,
                Day = x.Day,
                TimeSlot = $"{x.MorningStartTime:hh\\:mm} - {x.MorningEndTime:hh\\:mm} and {x.EveningStartTime:hh\\:mm} - {x.EveningEndTime:hh\\:mm}"
            }).ToList();

            return result;
        }


    }
}
