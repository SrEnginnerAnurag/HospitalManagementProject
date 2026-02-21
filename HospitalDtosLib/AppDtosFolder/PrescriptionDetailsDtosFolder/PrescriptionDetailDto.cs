namespace HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDetailsDtosFolder
{
    public class PrescriptionDetailDto
    {
        public int Pd_Id { get; set; }                // ✅ Response me ID chahiye
        public string MedicineName { get; set; }
        public string Dosage { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
    }
}
