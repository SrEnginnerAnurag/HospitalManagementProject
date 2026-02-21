using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.PatientLabTestFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PatientLabTestRepo.ServiceFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.PatientLabTestRepo
{
    public class PatientLabTestService: IPatientLabTestService
    {
        private readonly HospitalDbContext _hospitalDbContext;
        private readonly IMapper _mapper;
        public PatientLabTestService(HospitalDbContext hospitalDbContext , IMapper mapper)
        {
            _hospitalDbContext = hospitalDbContext; 
            _mapper = mapper;
        }

        public async Task<string> CreatePatientLabTest(PatientLabtTestCreateDtos patientLabtTestCreateDtos)
        {
            if (patientLabtTestCreateDtos == null)
            {
                throw new Exception( "Patient Lab Test data cannot be null.");
            }

            var TestCheck = await _hospitalDbContext.LabTestTable.FirstOrDefaultAsync(x => x.LabTestId == patientLabtTestCreateDtos.LabTestId);
            if (TestCheck == null)
            {
                throw new Exception("Lab Test not found.");
            }
             var map= _mapper.Map<PatientLabTestModel>(patientLabtTestCreateDtos);
            await _hospitalDbContext.PatientLabTestTable.AddAsync(map);
            await _hospitalDbContext.SaveChangesAsync();
            return "Patient Lab Test created successfully. please check the Response";

        }

        public async Task<List<PatientLabTestResponseDto>> GetAllPatientLabTests()
        {
            var allPatientLabTests = await _hospitalDbContext.PatientLabTestTable
                .Include( x=> x.AuthUser)
                .Include(x=>x.AuthUserModel)
                .Include(x=>x.LabTestModel)
                .Include(x => x.technicianModel)
                .ToListAsync();
            var mapdata = _mapper.Map<List<PatientLabTestResponseDto>>(allPatientLabTests);
            return mapdata;
        }

        public async Task<PatientLabTestResponseDto> GetPatientLabTestById(string Patient_Id)
        {
            var allPatientLabTests = await _hospitalDbContext.PatientLabTestTable.Where(x=>x.PatientId == Patient_Id)
                .Include(x => x.AuthUser)
                .Include(x => x.AuthUserModel)
                .Include(x => x.LabTestModel)
                .Include(x => x.technicianModel)
                .ToListAsync();
            var mapdata = _mapper.Map<PatientLabTestResponseDto>(allPatientLabTests);
            return mapdata;
        }
    }
}
