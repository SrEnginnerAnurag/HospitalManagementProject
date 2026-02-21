using System.Text.Json.Serialization;

namespace HospitalApplicationAPIProject.AppDtosFolder.DoctorAvailabilityFolder
{
    public class DoctorAvailabilityDto
    {
        public int DrAvailabilityId { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Day { get; set; }
        public string TimeSlot { get; set; }
    }
}
