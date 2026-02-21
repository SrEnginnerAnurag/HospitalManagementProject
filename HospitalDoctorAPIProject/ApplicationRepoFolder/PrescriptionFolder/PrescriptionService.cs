using System.Numerics;
using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDtosFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PrescriptionFolder.IserviceFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.PrescriptionFolder
{
    public class PrescriptionService: IPrescriptionService
    {
        private readonly HospitalDbContext _hospitalDbContext;
        private readonly IMapper _mapper;
        public PrescriptionService(HospitalDbContext hospitalDbContext , IMapper mapper)
        {
            _hospitalDbContext = hospitalDbContext;
            _mapper = mapper;
        }

        public async Task<PrescriptionResponseDto> CreatePrescriptionAsync(PrescriptionCreateDto prescriptionCreateDto)
        {
            using var transaction = _hospitalDbContext.Database.BeginTransaction();  //agar beech me koi error aaya, to sab rollback ho jayega — data corrupt nahi hoga.
            try
            { // Null Check hoga
                if (prescriptionCreateDto == null)
                { 
                    throw new Exception("Prescription data cannot be null.");
                }

                // Check Appointment Validity 
                var appointment = await _hospitalDbContext.AppointmentTable
                    .FirstOrDefaultAsync(a => a.AppointmentId == prescriptionCreateDto.AppointmentId);

                if (appointment == null)
                {
                    throw new Exception("Invalid AppointmentId: Appointment not found.");
                }

                if (appointment.Status != "Confirmed")
                {
                    throw new Exception("Your appointment has not been confirmed. Please check.");
                }

                // Check Payment Status
                var appointmentPayment = await _hospitalDbContext.AppointmentPaymentTable
                    .FirstOrDefaultAsync(p => p.PaymentId == prescriptionCreateDto.AppointmentId);

                if (appointmentPayment == null)
                {
                    throw new Exception("Appointment payment not found.");
                }

                if (appointmentPayment.PaymentStatus != "Paid")
                {
                    throw new Exception("Appointment payment is not successful.");
                }

                // Map Prescription
                var prescription = _mapper.Map<PrescriptionModel>(prescriptionCreateDto);
                prescription.PrescribeDate = prescriptionCreateDto.PrescribeDate;

                // List of test ko string me convert kar rahe hai.
                if (prescriptionCreateDto.TestName != null && prescriptionCreateDto.TestName.Any())
                    prescription.TestName = string.Join(", ", prescriptionCreateDto.TestName);


                // prescription details me data aa rha hai 
                prescription.PrescriptionDetails = prescriptionCreateDto.PrescriptionDetails
                    .Select(detailDto =>
                    {
                        var detail = _mapper.Map<PrescriptionDetailModel>(detailDto);
                        return detail;
                    }).ToList();

                // Save Prescription (EF will automatically insert child details)
                await _hospitalDbContext.PrescriptionTable.AddAsync(prescription);
                await _hospitalDbContext.SaveChangesAsync();

                // Fetch for response with Include , yaha response bhenjenge.
                var savedPrescription = await _hospitalDbContext.PrescriptionTable
                    .Include(p => p.PrescriptionDetails)
                    .FirstOrDefaultAsync(p => p.PrescriptionId == prescription.PrescriptionId);

                var responseDto = _mapper.Map<PrescriptionResponseDto>(savedPrescription);

                await transaction.CommitAsync();
                return responseDto;
            }  
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("An error occurred while creating the prescription.", ex);
            }
        }

        public async Task<List<PrescriptionResponseDto>> GetPrescriptionByDrIdAsync(string Doctor_Id , string patient_Id)
        {
            var prescriptions =  await _hospitalDbContext.PrescriptionTable.Include(p => p.PrescriptionDetails)
                .Where(p => p.DoctorId == Doctor_Id )
                .Where(x=>x.PatientId== patient_Id).ToListAsync();  // include ka use karne se prescription details bhi mil jayegi.

            if (prescriptions == null || prescriptions.Count == 0)
            {
                throw new Exception("No prescriptions found for the given doctor ID.");
            }
            // Doctor & Patient info (assuming IDs are same for AuthUser table)
            var doctor = await _hospitalDbContext.Users.FindAsync(Doctor_Id);
            var patient = await _hospitalDbContext.Users.FindAsync(patient_Id);

            var responseList = _mapper.Map<List<PrescriptionResponseDto>>(prescriptions);

            // Set DoctorName and PatientName
            foreach (var item in responseList)
            {
                item.DoctorName = doctor?.Name;
                item.PatientName = patient?.Name;
            }
            return responseList;
        }
    }
}
