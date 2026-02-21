using HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDetailsDtosFolder;

namespace HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDtosFolder
{
    public class PrescriptionResponseDto
    {
        public int PrescriptionId { get; set; }
        public int AppointmentId { get; set; }
        public string PatientId { get; set; }
        public string DoctorId { get; set; }
        public string Symptoms { get; set; }
        public string PrescribeDate { get; set; }
        public string Note { get; set; }
        public string DoctorName { get; set; }  
        public string PatientName { get; set; }
        public List<string> TestName { get; set; }

        public List<PrescriptionDetailCreateDto> PrescriptionDetails { get; set; }
    }
}
