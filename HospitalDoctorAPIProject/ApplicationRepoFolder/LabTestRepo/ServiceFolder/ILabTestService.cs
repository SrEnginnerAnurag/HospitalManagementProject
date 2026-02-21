using HospitalApplicationAPIProject.AppDtosFolder.LabTestFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.LabTestRepo.ServiceFolder
{
    public interface ILabTestService
    {
        Task AddLabTest (LabTestCreateDtos  labTestCreateDtos);
        Task<List<LabTestResponseDtos>> GetAllLabTests();
        Task UpdateLabTest(int id, LabTestCreateDtos labTestCreateDtos);
        Task DeleteLabTest(int id);
        Task<List<LabTestResponseDtos>> GetLabTestsByTechnicianId(Guid technicianId);
    }
}
