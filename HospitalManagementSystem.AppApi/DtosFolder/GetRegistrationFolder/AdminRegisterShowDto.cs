namespace JwtAuthenticationWebApi.DtosFolder.GetRegistrationFolder
{
    public class AdminRegisterShowDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Adharnumber { get; set; }
        public List<string> Role { get; set; }

        public string HospitalLicense { get; set; }
        public string HospitalName { get; set; }
        public string Owner { get; set; }
    }
}
