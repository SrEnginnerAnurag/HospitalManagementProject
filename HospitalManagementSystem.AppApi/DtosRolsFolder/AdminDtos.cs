using JwtAuthenticationWebApi.DtosFolder;

namespace JwtAuthenticationWebApi.DtosRolsFolder
{
    public class AdminDtos:RagistrationDtos
    {
        public string HospitalLicense { get; set; }
        public string HospitalName { get; set; }
        public string Owner { get; set; }
    }
}
