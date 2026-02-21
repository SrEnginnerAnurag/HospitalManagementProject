namespace JwtAuthenticationWebApi.DtosFolder.GetRegistrationFolder
{
    public class PatientRegisterShowDtos
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Adharnumber { get; set; }
        public List<string> Role { get; set; }

        public int DoctorId { get; set; }
        public string EmergencyContact { get; set; }
        public string BloodGroup { get; set; }
        public string MedicalHistory { get; set; }
    }
}
