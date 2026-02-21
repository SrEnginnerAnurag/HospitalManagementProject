namespace JwtAuthenticationWebApi.DtosFolder.GetRegistrationFolder
{
    public class NurseRegisterShowDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Adharnumber { get; set; }
        public List<string> Role { get; set; }

        public int D_id { get; set; }
        public string AssignedWard { get; set; }
        public string ShiftTime { get; set; }   
        public string NurseType { get; set; }    
        public int ExperienceInYears { get; set; }
    }
}
