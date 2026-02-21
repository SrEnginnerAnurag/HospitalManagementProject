using JwtAuthenticationWebApi.DtosFolder;

namespace JwtAuthenticationWebApi.DtosRolsFolder
{
    public class NurseDtos:RagistrationDtos
    {
        public int D_id {  get; set; }  
        public string AssignedWard { get; set; }  // e.g. ICU, General, Maternity

        public string ShiftTime { get; set; }     // e.g. Morning, Evening, Night

        public string NurseType { get; set; }     // e.g. Registered Nurse, Assistant Nurse
        public int ExperienceInYears { get; set; }
    }
}
