using System.Numerics;
using System.Threading.Tasks;
using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo.AppIServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo.IServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo
{
    public class AppointmentService:IAppointmentService
    {
        private readonly HospitalDbContext _applicationDbContextClass;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        public AppointmentService(HospitalDbContext applicationDbContextClass , IMapper mapper , IEmailService emailService)
        {
          _applicationDbContextClass = applicationDbContextClass;    
            _mapper = mapper;
            _emailService = emailService;   
        }

        public async Task<string>CreateAppointmentAsync(AppointmentDtos appointmentDtos)
        {
            using var transaction = await _applicationDbContextClass.Database.BeginTransactionAsync();
            try
            {

                // Null check
                if (appointmentDtos == null)
                {
                    return "Appointment Dto is Null.";
                }


                // Doctor Leave Check
                bool isOnLeave = await _applicationDbContextClass.DoctorLeaveTable
                    .AnyAsync(x => x.DoctorId == appointmentDtos.DoctorId &&
                                   x.LeaveDate == appointmentDtos.AppointmentDate);

                if (isOnLeave)
                {
                    return "Doctor is on leave for the selected date. Please choose another date.";
                }

                // Doctor Availability Check
                var allAvailability = await _applicationDbContextClass.DoctorAvailabilityTable
                    .Where(x => x.DoctorId == appointmentDtos.DoctorId)
                    .ToListAsync();


                // Appointment Slot Clash Check (doctor + date + time)
                bool isSlotTaken = await _applicationDbContextClass.AppointmentTable
                    .AnyAsync(a =>
                        a.DoctorId == appointmentDtos.DoctorId &&
                        a.AppointmentDate == appointmentDtos.AppointmentDate &&
                        a.AppointmentTime == appointmentDtos.AppointmentTime
                    );

                if (isSlotTaken) 
                {
                    // abb yah se Email notification ka kaam hoga 
                    var patientname = await _applicationDbContextClass.Users.FindAsync(appointmentDtos.PatientId);
                    var doctorname = await _applicationDbContextClass.Users.FindAsync(appointmentDtos.DoctorId);

                    if (patientname == null || doctorname == null)
                    {
                        return "Patient or Doctor not found.";
                    }

                    await _emailService.SendEmailAsync(
                         patientname.Email,     //  Email of jisko send karan hai 
                      "Doctor Availibility.", // Subject of the email
                      $"Dear {patientname.Name}, Your selected slot with Dr. {doctorname.Name} is already taken. Please choose another slot. Thakyou Jain Hospital Varansi." // Body of the email
                    );
                    return "This appointment slot is already taken. Please choose another time.";
                }

                // Save Appointment
                var mapAppointment = _mapper.Map<AppointmentModel>(appointmentDtos);
                mapAppointment.Status = AppointmentStatus.Pending.ToString(); // default status

                await _applicationDbContextClass.AppointmentTable.AddAsync(mapAppointment);
                await _applicationDbContextClass.SaveChangesAsync();

                // Load related names
                var doctor = await _applicationDbContextClass.Users.FindAsync(mapAppointment.DoctorId);
                var patient = await _applicationDbContextClass.Users.FindAsync(mapAppointment.PatientId);
                var receptionist = await _applicationDbContextClass.ReceptionistTable
                    .Include(r => r.AuthUser)
                    .FirstOrDefaultAsync(r => r.R_Id == mapAppointment.ReceptionistId);
                await _emailService.SendEmailAsync(
                       
                    patient.Email,     //  Email of jisko send karan hai 
                    "Appoitment Message.", // Subject of the email
                    $"Dear {patient.Name}, Appointment has been send to the Doctor. Please proceed to payment.Thank You Jain Hospital Varanasi." // Body of the email
                );

                //  Response Bhejenge 
                var response = _mapper.Map<AppointmentResponseDtos>(mapAppointment);
                response.DoctorName = doctor?.Name;
                response.PatientName = patient?.Name;
                response.ReceptionistName = receptionist?.AuthUser?.Name;

                await transaction.CommitAsync();

                return "Appointment has been send to the Doctor. Please proceed to payment.";

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Appointment Failed");
            }
        }
        public async Task<string> updatestatusAppointment(int appointment_id, string Patient_Id, string doctor_Id, AppointmentStatus appointmentStatus)
        {
            try
            {
                if (appointmentStatus == null)
                {
                    throw new Exception("Appointment status is null.");
                }

                var Checkappointment = await _applicationDbContextClass.AppointmentTable.FindAsync(appointment_id); // appoindment id ke base per check hoga.
                if (Checkappointment == null)
                { 
                    return "Appointrment not found.";
                }

                //patient_Id aur doctor_Id ke base per check hoga ki appointment usi Doctor ka hai ya nahi.
                if (Checkappointment.PatientId != Patient_Id || Checkappointment.DoctorId != doctor_Id)
                {
                    return "You are not authorized to update this appointment. It does not belong to you.";

                }

                Checkappointment.Status = appointmentStatus.ToString(); // Update the status to the new value
                await _applicationDbContextClass.SaveChangesAsync();

                if (appointmentStatus == AppointmentStatus.Pending)
                {
                    return "Appointment is still pending. Please wait for confirmation.";
                }

                if (appointmentStatus == AppointmentStatus.Cancelled)
                {
                    // abb yah se Email notification ka kaam hoga 
                    var patient = await _applicationDbContextClass.Users.FindAsync(Patient_Id);
                    var doctor = await _applicationDbContextClass.Users.FindAsync(doctor_Id);

                    await _emailService.SendEmailAsync(
                         patient.Email,
                      "Appointment Cancelled",
                      $"Dear {patient.Name},Your appointment with {doctor.Name} on {Checkappointment.AppointmentDate} at {Checkappointment.AppointmentTime} has been Cancelled. Thank you. Jain Hospital Varanasi."
                    );
                    return "Appointment  Cancelled.";
                }

                if (appointmentStatus == AppointmentStatus.Confirmed)
                {

                    // abb yah se Email notification ka kaam hoga 
                    var patient = await _applicationDbContextClass.Users.FindAsync(Patient_Id);
                    var doctor = await _applicationDbContextClass.Users.FindAsync(doctor_Id);

                    await _emailService.SendEmailAsync(
                         patient.Email,     //  Email of jisko send karan hai 
                      "Appointment Confirmed", // Subject of the email
                      $"Dear {patient.Name},Your appointment with {doctor.Name} on {Checkappointment.AppointmentDate} at {Checkappointment.AppointmentTime} has been confirmed. Thank you. Jain Hospital Varanasi." // Body of the email
                    );

                    return $"Appointment confirmed.Patient is {Patient_Id}, and Appointment Id is {appointment_id}";
                }

                return $"Appointment status updated to {appointmentStatus} successfully.";
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating appointment status", ex);
            }
        }
        public async Task<List<AppointmentResponseDtos>> GetAllAppointmentsAsync()
        {
            var res = await _applicationDbContextClass.AppointmentTable.ToListAsync();
            if (res == null || !res.Any())
            {
                throw new Exception("No appointments found.");
            }
            
            var result = new List<AppointmentResponseDtos>();
            foreach (var appointment in res)
            {
                var doctor = await _applicationDbContextClass.Users.FindAsync(appointment.DoctorId);
                var patient = await _applicationDbContextClass.Users.FindAsync(appointment.PatientId);

                // yaha do table me relationship hai ReceptionistTable aur AuthUser table ke beech me.ussme se receptionist ka naam uthana hai.
                var receptionist = await _applicationDbContextClass.ReceptionistTable.Include(r => r.AuthUser)
                                                                                .FirstOrDefaultAsync(r => r.R_Id == appointment.ReceptionistId);

                var response = _mapper.Map<AppointmentResponseDtos>(appointment);
                response.DoctorName = doctor?.Name; 
                response.PatientName = patient?.Name;
                response.ReceptionistName = receptionist?.AuthUser?.Name;

               result.Add(response);
            }
            return result;
            
        }


        public async Task<List<AppointmentResponseDtos>> GetAppointmentByIdAsync(string doctor_Id)
        {
            try
            {
                var checkDoctor = await _applicationDbContextClass.AppointmentTable.Where(x => x.DoctorId == doctor_Id).ToListAsync();
                if (checkDoctor == null || !checkDoctor.Any())
                {
                    throw new Exception("No appointments found for the specified doctor.");
                }

                var result = new List<AppointmentResponseDtos>();
                foreach (var appointment in checkDoctor)
                {
                    var doctor = await _applicationDbContextClass.Users.FindAsync(appointment.DoctorId);
                    var patient = await _applicationDbContextClass.Users.FindAsync(appointment.PatientId);

                    // yaha do table me relationship hai ReceptionistTable aur AuthUser table ke beech me.ussme se receptionist ka naam uthana hai.
                    var receptionist = await _applicationDbContextClass.ReceptionistTable.Include(r => r.AuthUser)
                                                                               .FirstOrDefaultAsync(r => r.R_Id == appointment.ReceptionistId);

                    var response = _mapper.Map<AppointmentResponseDtos>(appointment);
                    response.DoctorName = doctor?.Name; 
                    response.PatientName = patient?.Name;
                    response.ReceptionistName = receptionist?.AuthUser?.Name;

                    result.Add(response);
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error Not get Response appointments", ex);
            }
        }

        public async Task<string> DeleteAppointmentAsync(int id)
        {
            try
            {
                var checkAppointmentId = await _applicationDbContextClass.AppointmentTable.FirstOrDefaultAsync(x => x.AppointmentId == id);
                if (checkAppointmentId == null)
                {
                    throw new Exception("Appointment not found.");
                }
                 _applicationDbContextClass.AppointmentTable.Remove(checkAppointmentId);
                await _applicationDbContextClass.SaveChangesAsync();
                return "Appointment deleted successfully.";
            }
            catch (Exception ex)
            {
                throw new Exception("Appointment Delete Failed. ");
            }
        }


    }
}
