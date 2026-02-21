namespace HospitalApplicationAPIProject.AppDtosFolder.PatientLabTestFolder
{
    public class PatientLabTestResponseDto
    {
        public int P_L_T_Id { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public int LabTestId { get; set; }
        public string TestName { get; set; }
        public Guid Lab_T_Id { get; set; }
        public string TechnicianName { get; set; }
        public DateOnly TestDate { get; set; }
        public string Result { get; set; }
        public string Status { get; set; }
    }
}
