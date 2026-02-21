using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.LabTestFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTestRepo.ServiceFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.LabTestRepo
{
    public class LabTestService : ILabTestService
    {
        private readonly HospitalDbContext _hospitalDbContext;  
        private readonly IMapper _mapper;
        public LabTestService(HospitalDbContext hospitalDbContext , IMapper mapper)
        {
            _hospitalDbContext = hospitalDbContext;
            _mapper = mapper;   
        }

        public async Task AddLabTest(LabTestCreateDtos labTestCreateDtos)
        {
            if (labTestCreateDtos == null)
            {
                throw new Exception( "Lab test data cannot be null.");
            }
            var labTest = _mapper.Map<LabTestModel>(labTestCreateDtos);
            await _hospitalDbContext.LabTestTable.AddAsync(labTest);
            await _hospitalDbContext.SaveChangesAsync();
        }


        public async Task<List<LabTestResponseDtos>> GetAllLabTests()
        {
            var allLabTests = await _hospitalDbContext.LabTestTable
                             .Include(x => x.LabTechnician) // Important line
                             .ToListAsync();

            var mappedLabTests = _mapper.Map<List<LabTestResponseDtos>>(allLabTests);
            return mappedLabTests;
        }
      

        public async Task<List<LabTestResponseDtos>> GetLabTestsByTechnicianId(Guid technicianId)
        {
          var labTests =await _hospitalDbContext.LabTestTable
                .Where(x => x.LabTechnician.Lab_T_Id == technicianId)
                .Include(x => x.LabTechnician)
                .ToListAsync();
            if (labTests == null || !labTests.Any())
            {
                throw new Exception("No lab tests found for the specified technician.");
            }
            var mappedLabTests = _mapper.Map<List<LabTestResponseDtos>>(labTests);
            return mappedLabTests;
        }

        public async Task UpdateLabTest(int id, LabTestCreateDtos labTestCreateDtos)
        {
            var checkLabTest =await _hospitalDbContext.LabTestTable.FirstOrDefaultAsync(x => x.LabTestId == id);
            if (checkLabTest == null)
            {
                throw new Exception("Lab Test not found.");
            }
            var labTest = _mapper.Map<LabTestModel>(labTestCreateDtos);
                _hospitalDbContext.LabTestTable.Update(labTest);
          await _hospitalDbContext.SaveChangesAsync();


        }

        public async Task DeleteLabTest(int id)
        {
            var labTest =await _hospitalDbContext.LabTestTable.FindAsync(id);
            if (labTest == null)
            {
                throw new Exception("Lab Test not found.");
            }
            _hospitalDbContext.LabTestTable.Remove(labTest);
            await _hospitalDbContext.SaveChangesAsync();
        }
    }
}
