namespace JwtAuthenticationWebApi.DtosFolder.GetRegistrationFolder
{
    public class ReceptionistRegisterShowDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber {  get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Adharnumber { get; set; }
        public List<string> Role { get; set; }

        public string Gender { get; set; }
        public string Qualification { get; set; }
        public DateOnly JoiningDate { get; set; }
        public string Worktime { get; set; }
    }
}
