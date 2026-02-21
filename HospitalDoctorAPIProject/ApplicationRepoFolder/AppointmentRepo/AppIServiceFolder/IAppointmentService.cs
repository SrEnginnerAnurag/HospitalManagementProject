using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo.AppIServiceFolder
{
    public interface IAppointmentService
    {
        //appointment
        Task<string> CreateAppointmentAsync(AppointmentDtos appointmentDtos);
        Task<string> updatestatusAppointment(int appointment_Id ,  string Patient_Id , string doctor_Id ,AppointmentStatus appointmentStatus);

        Task<List<AppointmentResponseDtos>> GetAllAppointmentsAsync();
        Task<List<AppointmentResponseDtos>> GetAppointmentByIdAsync(string doctor_Id);
        Task<string> DeleteAppointmentAsync(int id);


    }
}
