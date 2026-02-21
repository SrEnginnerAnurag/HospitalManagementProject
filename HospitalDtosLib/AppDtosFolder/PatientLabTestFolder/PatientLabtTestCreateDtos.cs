namespace HospitalApplicationAPIProject.AppDtosFolder.PatientLabTestFolder
{
    public class PatientLabtTestCreateDtos
    {
        public string DoctorId { get; set; }
        public string PatientId { get; set; }
        public int LabTestId { get; set; }
        public Guid Lab_T_Id { get; set; }
        public DateOnly TestDate { get; set; }
        public string Result { get; set; }
        public string Status { get; set; }
    }
}
