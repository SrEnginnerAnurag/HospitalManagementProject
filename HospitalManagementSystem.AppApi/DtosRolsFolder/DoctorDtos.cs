using System.Text.Json.Serialization;
using JwtAuthenticationWebApi.DtosFolder;

namespace JwtAuthenticationWebApi.DtosRolsFolder
{
    public class DoctorDtos:RagistrationDtos
    {
      
        public string Qualification { get; set; }
        public string Department { get; set; }
        public string Availability { get; set; }

    }
}
