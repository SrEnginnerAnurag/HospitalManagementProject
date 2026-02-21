using HospitalApplicationAPIProject.AppDtosFolder.DoctorLeaveFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorLeaveRepo.IserviceFolder
{
    public interface IDoctorLeaveService
    {
        Task<string> AddDoctorLeaveAsync(DoctorLeaveCreateDto doctor);
        Task<List<DoctorLeaveDto>> GetDoctorLeavesByDoctorIdAsync(string Dr_Id);
    }
}
