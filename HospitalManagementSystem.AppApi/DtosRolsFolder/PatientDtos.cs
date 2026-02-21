using JwtAuthenticationWebApi.DtosFolder;

namespace JwtAuthenticationWebApi.DtosRolsFolder
{
    public class PatientDtos:RagistrationDtos
    {
        public int DoctorId { get; set; }
        public string EmergencyContact { get; set; }
        public string BloodGroup { get; set; }
        public string MedicalHistory { get; set; }
    }
}
