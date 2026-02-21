using System.Text.Json.Serialization;

namespace HospitalApplicationAPIProject.AppDtosFolder.DoctorAvailabilityFolder
{
    public class DoctorAvailabilityCreateDto
    {
        public string DoctorId { get; set; }

        public string Day { get; set; }
        public string MorningStartTime { get; set; }
        public string MorningEndTime { get; set; }

        public string EveningStartTime { get; set; }
        
        public string EveningEndTime { get; set; }

    }
}
