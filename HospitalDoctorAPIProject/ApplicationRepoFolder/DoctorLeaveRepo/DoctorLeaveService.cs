using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.DoctorLeaveFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorLeaveRepo.IserviceFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorLeaveRepo
{
    public class DoctorLeaveService :IDoctorLeaveService
    {
        private readonly HospitalDbContext _hospitalDbContext;
        private readonly IMapper _mapper;
        public DoctorLeaveService( HospitalDbContext hospitalDbContext , IMapper mapper)
        {
            _hospitalDbContext = hospitalDbContext;
            _mapper = mapper;
        }

        public async Task<string> AddDoctorLeaveAsync(DoctorLeaveCreateDto doctorLeaveCreateDto)
        {
            try
            {
                // Check if leave already exists for the doctor on that day
                //var alreadyExists = await _hospitalDbContext.DoctorLeaveTable
                //    .AnyAsync(x => x.DoctorId == doctorLeaveCreateDto.DoctorId && x.LeaveDate == doctorLeaveCreateDto.LeaveDate);

                //if (alreadyExists)
                //{
                //    throw new Exception("Doctor is already marked on leave for this date.");
                //}

                var model = _mapper.Map<DoctorLeaveModel>(doctorLeaveCreateDto);
                await _hospitalDbContext.DoctorLeaveTable.AddAsync(model);
                await _hospitalDbContext.SaveChangesAsync();

                return "Doctor leave added successfully.";
            }
            catch (Exception ex)
            {
                throw new Exception("Doctor Not Take leave.");
            }
        }

        public async Task<List<DoctorLeaveDto>> GetDoctorLeavesByDoctorIdAsync(string Dr_Id)
        {
            try
            {
                var leaves = await _hospitalDbContext.DoctorLeaveTable
               .Include(d => d.Doctor)  // Jab DoctorLeaveModel laa rahe ho to uske saath Doctor ka detail (navigation property) bhi le aao.
               .Where(x => x.DoctorId == Dr_Id)
               .ToListAsync();
                var mapData = _mapper.Map<List<DoctorLeaveDto>>(leaves);
                return mapData;
            }
            catch (Exception ex)
            {
                throw new Exception();
            }
        }
    }
}
