using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder;
using HospitalApplicationAPIProject.AppDtosFolder.DoctorAvailabilityFolder;
using HospitalApplicationAPIProject.AppDtosFolder.LabTechnicianFolder;
using HospitalApplicationAPIProject.AppDtosFolder.LabTestFolder;
using HospitalApplicationAPIProject.AppDtosFolder.PatientLabTestFolder;
using HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDetailsDtosFolder;
using HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDtosFolder;

namespace HospitalApplicationAPIProject.MappperProfilefolder
{
    public class AppProfileClass:Profile
    {
        public AppProfileClass()
        {


            CreateMap<AppointmentDtos, AppointmentModel>()
               .ForMember(dest => dest.DoctorId, act => act.MapFrom(src => src.DoctorId))
               .ForMember(dest => dest.AppointmentDate, act => act.MapFrom(src => src.AppointmentDate))
               .ForMember(dest => dest.ModeOfAppointment, act => act.MapFrom(src => src.ModeOfAppointment)).ReverseMap();
            CreateMap<AppointmentModel, AppointmentResponseDtos>()
                .ForMember(dest => dest.AppointmentId, act => act.MapFrom(src => src.AppointmentId))
                .ForMember(dest => dest.DoctorId, act => act.MapFrom(src => src.DoctorId))
                .ForMember(dest => dest.DoctorName, act => act.MapFrom(src => src.Doctor.Name)) // Assuming Doctor has a Name property
                .ForMember(dest => dest.PatientId, act => act.MapFrom(src => src.PatientId))
                .ForMember(dest => dest.PatientName, act => act.MapFrom(src => src.Patient.Name)) // Assuming Patient has a Name property
                .ForMember(dest => dest.AppointmentDate, act => act.MapFrom(src => src.AppointmentDate))
                .ForMember(dest => dest.AppointmentTime, act => act.MapFrom(src => src.AppointmentTime))
                .ForMember(dest => dest.status, act => act.MapFrom(src => src.Status))
                .ForMember(dest => dest.ModeOfAppointment, act => act.MapFrom(src => src.ModeOfAppointment)).ReverseMap();


            CreateMap<DoctorAvailabilityCreateDto, DoctorAvailabilityModel>().ReverseMap();
            CreateMap<DoctorAvailabilityModel, DoctorAvailabilityDto>().ReverseMap();


            CreateMap<AppointmentPaymentCreateDto, AppointmentPaymentModel>()
                .ForMember(dest => dest.AppointmentId, act => act.MapFrom(src => src.AppointmentId))
                .ForMember(dest => dest.PaymentMode, act => act.MapFrom(src => src.PaymentMode))
                .ForMember(dest => dest.PaymentStatus, act => act.MapFrom(src => src.PaymentStatus))
                .ForMember(dest => dest.TotalAmount, act => act.MapFrom(src => src.Amount)).ReverseMap();
            CreateMap<AppointmentPaymentModel, AppointmentPaymentDto>()
                .ForMember(dest => dest.AppointmentId, act => act.MapFrom(src => src.AppointmentId))
                .ForMember(dest => dest.PaymentMode, act => act.MapFrom(src => src.PaymentMode))
                .ForMember(dest => dest.PaymentStatus, act => act.MapFrom(src => src.PaymentStatus))
                .ForMember(dest => dest.Amount, act => act.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.PaymentId, act => act.MapFrom(src => src.PaymentId))
                .ForMember(dest => dest.TransactionId, act => act.MapFrom(src => src.TransactionId)).ReverseMap();



            CreateMap<PrescriptionCreateDto , PrescriptionModel>().ReverseMap();
            CreateMap<PrescriptionDetailModel , PrescriptionDetailCreateDto>().ReverseMap();


            CreateMap<PrescriptionModel, PrescriptionResponseDto>()
                 .ForMember(dest => dest.TestName, opt => opt.MapFrom(src => src.TestName != null ? src.TestName.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList() : new List<string>()));
            CreateMap<PrescriptionDetailModel, PrescriptionDetailDto>();


            CreateMap<LabTechnicianDtos , LabTechnicianModel>().ReverseMap();
            CreateMap<LabTechnicianModel, LabTechnicianResponse >().ReverseMap();


            CreateMap<LabTestCreateDtos, LabTestModel>().ReverseMap();
            CreateMap<LabTestModel, LabTestResponseDtos>()
                .ForMember(dest => dest.LabTechnicianName, opt => opt.MapFrom(src => src.LabTechnician.Lab_T_Name)).ReverseMap();


            CreateMap<PatientLabtTestCreateDtos, PatientLabTestModel>();
            CreateMap<PatientLabTestModel, PatientLabTestResponseDto>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.AuthUser.Name))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.AuthUserModel.Name))
                .ForMember(dest => dest.TestName, opt => opt.MapFrom(src => src.LabTestModel.TestName))
                .ForMember(dest => dest.TechnicianName, opt => opt.MapFrom(src => src.technicianModel.Lab_T_Name));



        }
    }
}
