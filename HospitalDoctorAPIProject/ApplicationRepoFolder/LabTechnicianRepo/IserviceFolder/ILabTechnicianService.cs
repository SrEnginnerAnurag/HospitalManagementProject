using HospitalApplicationAPIProject.AppDtosFolder.LabTechnicianFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.LabTechnicianRepo.IserviceFolder
{
    public interface ILabTechnicianService
    {
        Task AddTechnician(LabTechnicianDtos labTechnicianDtos);
        Task<List<LabTechnicianResponse>> GetAllTechnician();
        Task UpdateTechnician(Guid id, LabTechnicianDtos labTechnicianDtos);
        Task DeleteTechnician(Guid id);
    }
}
