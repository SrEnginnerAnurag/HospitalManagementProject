using HospitalApplicationAPIProject.AppDtosFolder.PatientLabTestFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.PatientLabTestRepo.ServiceFolder
{
    public interface IPatientLabTestService
    {
        Task<string> CreatePatientLabTest(PatientLabtTestCreateDtos patientLabtTestCreateDtos);
        Task<List<PatientLabTestResponseDto>> GetAllPatientLabTests();
        Task<PatientLabTestResponseDto> GetPatientLabTestById(string Patient_Id);

    }
}
