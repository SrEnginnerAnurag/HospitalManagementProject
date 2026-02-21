using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.LabTechnicianFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTechnicianRepo.IserviceFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.LabTechnicianRepo
{
    public class LabTechnicianService:ILabTechnicianService
    {
        private readonly HospitalDbContext _hospitalDbContext;
        private readonly IMapper _mapper;
        public LabTechnicianService(HospitalDbContext hospitalDbContext , IMapper mapper)
        {
            _hospitalDbContext = hospitalDbContext; 
            _mapper = mapper;
        }

        public async Task AddTechnician(LabTechnicianDtos labTechnicianDtos)
        {
           if (labTechnicianDtos == null)
           {
             throw new ArgumentNullException(nameof(labTechnicianDtos), "Lab Technician data cannot be null.");
           }
            var labTechnician = _mapper.Map<LabTechnicianModel>(labTechnicianDtos);
            await  _hospitalDbContext.LabTechnicianTable.AddAsync(labTechnician);
            await _hospitalDbContext.SaveChangesAsync();
        }


        public async Task<List<LabTechnicianResponse>> GetAllTechnician()
        {
            var getAllTechnician = await _hospitalDbContext.LabTechnicianTable.ToListAsync();
            if (getAllTechnician == null || !getAllTechnician.Any())
            {
                throw new Exception("No lab technicians found.");
            }
            var mappedTechnicians = _mapper.Map<List<LabTechnicianResponse>>(getAllTechnician);
            return mappedTechnicians;
        }



        public async Task UpdateTechnician(Guid id, LabTechnicianDtos labTechnicianDtos)
        {
           var checkTechnician =await _hospitalDbContext.LabTechnicianTable.FirstOrDefaultAsync(x => x.Lab_T_Id == id);
            if (checkTechnician == null)
            {
                throw new Exception("Lab Technician not found.");
            }
            var labTechnician = _mapper.Map<LabTechnicianModel>(labTechnicianDtos);
            labTechnician.Lab_T_Id = id; // Ensure the ID is set for the update
            _hospitalDbContext.LabTechnicianTable.Update(labTechnician);
            await _hospitalDbContext.SaveChangesAsync();
        }


        public async Task DeleteTechnician(Guid id)
        {
            var deleteTechnician = await _hospitalDbContext.LabTechnicianTable.FindAsync(id);
            _hospitalDbContext.LabTechnicianTable.Remove(deleteTechnician);
            await _hospitalDbContext.SaveChangesAsync();
        }
    }
}
