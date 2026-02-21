using HospitalApplicationAPIProject.AppDtosFolder.DoctorAvailabilityFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo.IServiceFolder
{
    public interface IDoctorAvailabilityService
    {
        Task<string> AddDrAvailabilityAsync(DoctorAvailabilityCreateDto  doctorAvailabilityCreateDto);
        Task<List<DoctorAvailabilityDto>> GetDoctorAvailabilityAsync(string id);
        Task<List<DoctorAvailabilityDto>> GETAllDoctorAvailability();
    }
}
