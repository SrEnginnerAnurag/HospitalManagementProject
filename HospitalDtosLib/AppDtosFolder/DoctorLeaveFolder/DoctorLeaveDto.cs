namespace HospitalApplicationAPIProject.AppDtosFolder.DoctorLeaveFolder
{
    public class DoctorLeaveDto
    {
        public int LeaveId { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string LeaveDate { get; set; }
        public string Reason { get; set; }
    }
}
