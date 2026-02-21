using HospitalAllModel;
using JwtAuthenticationWebApi.DtosFolder;
using JwtAuthenticationWebApi.DtosFolder.GetRegistrationFolder;
using JwtAuthenticationWebApi.DtosRolsFolder;

namespace JwtAuthenticationWebApi.RepoFolder.ServiceFolder
{
    public interface IAuthService
    {
        // create registration and get role.
        Task<AuthUserModel> CreateUSerRagistraion(RagistrationDtos ragistrationDtos);
        Task<bool> AssignRole(string email, string roleName);

        Task<string> RegisterDoctorAsync(DoctorDtos doctorDtos);
        Task<string> PatientRegistration(PatientDtos patientDtos);
        Task<string> NurseRegistration(NurseDtos nurseDtos);
        Task<string> AdminRegistration(AdminDtos adminDtos);
        Task<string> ReceptionistRegistration(ReceptionistDtos receptionistDtos);

        //Login 
        Task<LoginResponseDtos> UserLogin(LoginDtos loginDtos);

        //forgot and reset password.
        Task<string> ForgotPassword(ForgotPasswordDtos forgotPasswordDtos); 
        Task<string> ResetPassword(ResetPasswordDtos resetPasswordDtos);


        //Get All Registration 
        Task<List<AdminRegisterShowDto>> GetAllAdminRegistration();
        Task<List<DoctorRegisterShowDto>> GetAllDoctorRegistration();
        Task<List<NurseRegisterShowDto>> GetAllNurseRegistration();
        Task<List<PatientRegisterShowDtos>> GetAllPatientRegistration();
        Task<List<ReceptionistRegisterShowDto>> GetAllReceptionistRegistration();
    }
}
