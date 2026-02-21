using JwtAuthenticationWebApi.DtosFolder;

namespace JwtAuthenticationWebApi.DtosRolsFolder
{
    public class ReceptionistDtos: RagistrationDtos
    {
        public string Gender { get; set; }
        public string Qualification { get; set; }
        public DateOnly JoiningDate { get; set; }
        public string Worktime { get; set; }
    }
}
