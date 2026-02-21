using HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDtosFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.PrescriptionFolder.IserviceFolder
{
    public interface IPrescriptionService
    {
        Task<PrescriptionResponseDto> CreatePrescriptionAsync(PrescriptionCreateDto  prescriptionCreateDto);
        Task<List<PrescriptionResponseDto>> GetPrescriptionByDrIdAsync(string Doctor_Id, string patient_Id);
    }
}
