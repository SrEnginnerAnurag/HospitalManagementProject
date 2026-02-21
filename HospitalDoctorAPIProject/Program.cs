
using System.Reflection;
using System.Text.Json.Serialization;
using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentPaymentRepo;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentPaymentRepo.IserviceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo.AppIServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo.IServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTechnicianRepo;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTechnicianRepo.IserviceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTestRepo;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTestRepo.ServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PatientLabTestRepo;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PatientLabTestRepo.ServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PrescriptionFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PrescriptionFolder.IserviceFolder;
using HospitalApplicationAPIProject.GlobalExceptionHandlingFolder.ExtensionFolder;
using HospitalApplicationAPIProject.MappperProfilefolder;
//using HospitalApplicationAPIProject.AppDbContextFolder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace HospitalDoctorAPIProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

//==============================================================================================================================================================

            builder.Services.AddDbContext<HospitalDbContext>(res => 
            {
              res.UseSqlServer(builder.Configuration.GetConnectionString("dbcs"),
                    b => b.MigrationsAssembly("HospitalApplicationAPIProject"));

            });

            builder.Services.AddAutoMapper(typeof(AppProfileClass));

            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IAppointmentPaymentService, AppointmentPaymentService>();
            builder.Services.AddScoped<IDoctorAvailabilityService, DoctorAvailabilityService>();
            builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
            builder.Services.AddScoped<ILabTechnicianService, LabTechnicianService>();
            builder.Services.AddScoped<ILabTestService, LabTestService>();
            builder.Services.AddScoped<IPatientLabTestService, PatientLabTestService>();


            // for the email notification service, we will add it later.
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddScoped<IEmailService, EmailService>();  

            builder.AddTokenConfiguration();


            // sabse pahle EnumSchemaFilter ko add karna hai taki AppointmentStatus enum ko string ke roop me show kar sake swager per.
            // ye sara kaam swagerper AppointmentStatus ko Pedding, confirmed , cancelled show karne ke liye hai. ye sab by default hai.
            builder.Services.AddControllers()
             .AddJsonOptions(options =>
             {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
             });

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Hospital API", Version = "v1" });
                c.SchemaFilter<EnumSchemaFilter>(); ; // <- Important to show enums as names

                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }
            });

           

//=================================================================================================================================================================
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Custom Middle ware Use  for the global exception handling.
            app.UseMiddleware<ExceptionHandler>();

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
