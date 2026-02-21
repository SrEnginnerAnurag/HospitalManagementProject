using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalAllModel;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDbContextLib
{
    public class HospitalDbContext:IdentityDbContext<AuthUserModel>
    {
        public HospitalDbContext( DbContextOptions<HospitalDbContext> options):base(options)
        {

        }

        public DbSet<AdminModel> AdminTable { get; set; }
        public DbSet<DoctorModel> doctorTable { get; set; }
        public DbSet<DoctorAvailabilityModel>  DoctorAvailabilityTable { get; set; }
        public DbSet<DoctorLeaveModel> DoctorLeaveTable { get; set; }
        public DbSet<PatientModel> patientTable { get; set; }
        public DbSet<NurseModel> nurcesTable { get; set; }
        public DbSet<ReceptionistModel> ReceptionistTable { get; set; } 
        public DbSet<AppointmentModel> AppointmentTable { get; set; }
        public DbSet<AppointmentPaymentModel> AppointmentPaymentTable { get; set; }
        public DbSet<PrescriptionModel> PrescriptionTable { get; set; }
        public DbSet<PrescriptionDetailModel> PrescriptionDetailTable { get; set; }
        public DbSet<LabTechnicianModel>  LabTechnicianTable { get; set; }
        public DbSet<LabTestModel> LabTestTable { get; set; }
        public DbSet<PatientLabTestModel>  PatientLabTestTable { get; set; }
        //public DbSet<EmailSettings> EmailSettingsTable { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AdminModel>().ToTable("AdminTable");
            modelBuilder.Entity<DoctorModel>().ToTable("doctorTable");
            modelBuilder.Entity<DoctorAvailabilityModel>().ToTable("DoctorAvailabilityTable");
            modelBuilder.Entity<DoctorLeaveModel>().ToTable("DoctorLeaveTable");
            modelBuilder.Entity<PatientModel>().ToTable("patientTable");
            modelBuilder.Entity<NurseModel>().ToTable("nurcesTable");
            modelBuilder.Entity<AppointmentModel>().ToTable("AppointmentTable");
            modelBuilder.Entity<AppointmentPaymentModel>().ToTable("AppointmentPaymentTable");
            modelBuilder.Entity<PrescriptionModel>().ToTable("PrescriptionTable");
            modelBuilder.Entity<PrescriptionDetailModel>().ToTable("PrescriptionDetailTable");
            modelBuilder.Entity<ReceptionistModel>().ToTable("ReceptionistTable");
            modelBuilder.Entity<LabTechnicianModel>().ToTable("LabTechnicianTable");
            modelBuilder.Entity<LabTestModel>().ToTable("LabTestTable");
            modelBuilder.Entity<PatientLabTestModel>().ToTable("PatientLabTestTable");
            //modelBuilder.Entity<EmailSettings>().ToTable("EmailSettingsTable");

            modelBuilder.Entity<PatientModel>()
                .HasOne(p => p.Doctor)
                .WithMany(d => d.patients)
                .HasForeignKey(p => p.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppointmentModel>()
                .HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);  

            modelBuilder.Entity<AppointmentModel>()
                .HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<PrescriptionModel>()
                .HasOne(p => p.Appointment)
                .WithMany()
                .HasForeignKey(p => p.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);  

            modelBuilder.Entity<AppointmentModel>()
                .Property(a => a.Status)
                .HasConversion<string>();

            modelBuilder.Entity<AppointmentModel>()
                .HasOne(a => a.Receptionist)
                .WithMany(r => r.Appointments)
                .HasForeignKey(a => a.ReceptionistId)
                .HasPrincipalKey(r => r.R_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PatientLabTestModel>()
                .HasOne(x => x.LabTestModel)
                .WithMany()
                .HasForeignKey(x => x.LabTestId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<PatientLabTestModel>()
                .HasOne(x => x.technicianModel)
                .WithMany(x => x.PatientLabTests)
                .HasForeignKey(x => x.Lab_T_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NurseModel>()
              .HasOne(x => x.Doctor)
              .WithMany()
              .HasForeignKey(x => x.D_id)
              .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
