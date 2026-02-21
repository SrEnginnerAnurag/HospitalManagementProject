using Microsoft.AspNetCore.Identity;

namespace HospitalmanagementProjectAuthenticationApi.ModelFolder
{
    public class AuthUserModel:IdentityUser
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string PortNumber { get; set; }
        public string Role { get; set; }
    }
}
