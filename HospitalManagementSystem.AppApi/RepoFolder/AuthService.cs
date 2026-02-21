using ApplicationDbContextLib;
using HospitalAllModel;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder;
//using JwtAuthenticationWebApi.AuthDataFolder;
using JwtAuthenticationWebApi.DtosFolder;
using JwtAuthenticationWebApi.DtosFolder.GetRegistrationFolder;
using JwtAuthenticationWebApi.DtosRolsFolder;
using JwtAuthenticationWebApi.RepoFolder.ServiceFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtAuthenticationWebApi.RepoFolder
{
    public class AuthService:IAuthService
    {
        private readonly HospitalDbContext _authDataDbContext;
        private readonly UserManager<AuthUserModel> _userManagermodel;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IJwtTokenGenratorsService _jwtTokenGenratorsService;
        private readonly IEmailService _emailService;

        public AuthService(HospitalDbContext  authDataDbContext, UserManager<AuthUserModel>  userManager , RoleManager<IdentityRole>  roleManager, IJwtTokenGenratorsService jwtTokenGenratorsService , IEmailService emailService)
        {
             _authDataDbContext = authDataDbContext;
            _userManagermodel = userManager;
            _roleManager = roleManager;
            _jwtTokenGenratorsService = jwtTokenGenratorsService;
            _emailService = emailService;
        }

       

        public async Task<bool> AssignRole(string email, string roleName)
        {
            try
            {
                var user = await _authDataDbContext.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());
                if (user == null)
                {
                    throw new Exception("USer Not Found.");
                }
                if (!_roleManager.RoleExistsAsync(roleName).GetAwaiter( ).GetResult())
                {
                    _roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
                }
                await _userManagermodel.AddToRoleAsync(user, roleName);
                return true;
            }
            catch (Exception ex) 
            {
                throw new Exception("Role is not Create.");
            }
        }

        public async Task<AuthUserModel> CreateUSerRagistraion(RagistrationDtos ragistrationDtos)
        {
            try
            {
                if (ragistrationDtos == null) 
                {
                    throw new ArgumentNullException("Please Give the Data.");
                }

                var emailcheck = await _userManagermodel.FindByEmailAsync(ragistrationDtos.Email);
                if (emailcheck != null)
                {
                    throw new Exception("User Allready Exists.");
                }

                var user = new AuthUserModel()
                {
                   UserName = ragistrationDtos.Email,
                   Email = ragistrationDtos.Email,
                   Name = ragistrationDtos.Name,
                   PhoneNumber = ragistrationDtos.PhoneNumber,
                   Address = ragistrationDtos.Address,
                   AdharNo = ragistrationDtos.Adharnumber
                    
                };
                var result = await _userManagermodel.CreateAsync(user, ragistrationDtos.Password);
                if (result.Succeeded)
                {

                    // assingn to role List of role ke liye.
                    if (ragistrationDtos.Role != null && ragistrationDtos.Role.Any())
                    {
                        foreach ( var listRole in ragistrationDtos.Role)
                        {
                            await AssignRole(user.Email , listRole);
                        }
                    }

                    // Single role ke liye.
                    //await AssignRole(user.Email, ragistrationDtos.Role);

                }
                else 
                {
                    //return result.Errors.FirstOrDefault().Description;
                }

                    return user;
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<string> AdminRegistration(AdminDtos adminDtos)
        {
            using var transaction = await _authDataDbContext.Database.BeginTransactionAsync();
            try
            {
                var user = await CreateUSerRagistraion(adminDtos);

                var admin = new AdminModel()
                {
                    AuthUserId = user.Id,
                    HospitalLicense = adminDtos.HospitalLicense,
                    HospitalName = adminDtos.HospitalName,
                    Owner = adminDtos.Owner,
                };
                await _authDataDbContext.AdminTable.AddAsync(admin);
                await _authDataDbContext.SaveChangesAsync();

                // abb yah se Email notification ka kaam hoga 
                await _emailService.SendEmailAsync(
                     adminDtos.Email,
                  "Admin Registration.",
                  $"Dear {adminDtos.Name}, your Registration Successfully, Thank you. Jain Health Care Hospital Varanasi."
                );
                await transaction.CommitAsync();
                return "Admin Registration successfully.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return $"Admin Registraction Failed :{ex.Message}";
            }

        }

        public async Task<string> RegisterDoctorAsync(DoctorDtos doctorDtos)
        {
            using var transaction = await _authDataDbContext.Database.BeginTransactionAsync(); //"Transaction likhne se data ek saath sahi se save hota hai ya bilkul nahi hota — bina transaction ke aadha data save hone ka risk rehta hai."

            try
            {
                var user = await CreateUSerRagistraion(doctorDtos);

                // Doctor-specific saving
                var doctor = new DoctorModel
                {
                    Qualification = doctorDtos.Qualification,
                    Department = doctorDtos.Department,
                    Availability = doctorDtos.Availability,
                    AuthUserId = user.Id,
                };

                await _authDataDbContext.doctorTable.AddAsync(doctor);
                await _authDataDbContext.SaveChangesAsync();
                await _emailService.SendEmailAsync(
                    doctorDtos.Email,
                    "Doctor Registration",
                    $"Dear {doctorDtos.Name}, your registration as a doctor was successful. Thank you for joining Jain health care hospital varanasi."
                ); //"Email bhejne se user ko confirmation milta hai ki uski registration successful hai."
                

                await transaction.CommitAsync(); //"Sab kuch sahi chal gaya hai, ab database mein permanently changes save kar do."

                return "Doctor registered successfully";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); //"Jo bhi changes ab tak transaction mein kiye gaye hain, unhe wapas le lo — jaise kuch hua hi nahi."
                return $"Doctor registration failed: {ex.Message}";
            }
        }

        public async Task<string> PatientRegistration(PatientDtos patientDtos)
        {
           using var  transaction = await _authDataDbContext.Database.BeginTransactionAsync();
            try
            {
                var user = await CreateUSerRagistraion(patientDtos);

                var patient = new PatientModel()
                {
                     EmergencyContact = patientDtos.EmergencyContact,
                     BloodGroup = patientDtos.BloodGroup,
                     MedicalHistory = patientDtos.MedicalHistory,
                     AuthUserId = user.Id,
                     DoctorId = patientDtos.DoctorId,
                    
                   
                };

                await _authDataDbContext.patientTable.AddAsync(patient);
                await _authDataDbContext.SaveChangesAsync();

                await _emailService.SendEmailAsync(
                    patientDtos.Email,
                    "Patient Registration",
                    $"Dear {patientDtos.Name}, your registration as a patient was successful. Thank you." +
                    $" Jain health care hospital varanasi."
                ); //"Email bhejne se user ko confirmation milta hai ki uski registration successful hai."

                await transaction.CommitAsync();
                return "patient registration successfully.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return $"Doctor registration Failed : {ex.Message}";
            }
        }

        public async Task<string> NurseRegistration(NurseDtos nurseDtos)
        {
            using var transaction = await _authDataDbContext.Database.BeginTransactionAsync();

            try
            {
                var user = await CreateUSerRagistraion(nurseDtos);

                var nurse = new NurseModel()
                {
                    AuthUserId = user.Id,
                    D_id = nurseDtos.D_id,
                    NurseType = nurseDtos.NurseType,
                    ExperienceInYears = nurseDtos.ExperienceInYears,
                    AssignedWard = nurseDtos.AssignedWard,
                    ShiftTime = nurseDtos.ShiftTime,
                };
                await _authDataDbContext.nurcesTable.AddAsync(nurse);
                await _authDataDbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return "Nurces Resgistration successfully.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return $"Doctor registration Failed : {ex.Message}";
            }
        }

        public async Task<string> ReceptionistRegistration(ReceptionistDtos receptionistDtos)
        {
           using var transaction = await _authDataDbContext.Database.BeginTransactionAsync();
            try
            {
                var user =  await CreateUSerRagistraion(receptionistDtos);
                var receptionist = new ReceptionistModel()
                {
                     AuthUserId = user.Id,
                     Gender =  receptionistDtos.Gender,
                     Qualification = receptionistDtos.Qualification,
                     JoiningDate = receptionistDtos.JoiningDate,
                     Worktime = receptionistDtos.Worktime,
                };
                await _authDataDbContext.ReceptionistTable.AddAsync(receptionist);
                await _authDataDbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return "Receptionist Registration successfully.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Receptionist registration Failed : {ex.Message}");
            }
        }


        public async Task<LoginResponseDtos> UserLogin(LoginDtos loginDtos)
          {
            try
            {
             var user = await _authDataDbContext.Users.FirstOrDefaultAsync(x => x.UserName.ToLower() == loginDtos.Email.ToLower());
                if (user == null)
                {
                    throw new Exception("User Name is Not Valid. Please Enter the Correct UserName. ");
                }

                var password = await _userManagermodel.CheckPasswordAsync(user, loginDtos.Password);
                if (!password)
                {
                    throw new Exception("Password is Incorrect. Please Enter the Correct Password.");
                }

                AuthUserDtos userdtos1 = new()
                {   
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber
                };

                var roles = await _userManagermodel.GetRolesAsync(user);
                LoginResponseDtos loginResponseDtos = new ()
                {
                    User = userdtos1,
                    Token = _jwtTokenGenratorsService.GenerateToken(user, roles)
                };
                return loginResponseDtos;
            }
            catch (Exception)
            {
                
            }
            return new LoginResponseDtos()
            {
                User = null,
                Token = " "
            };
        }

        //Get All Registration.
        public async Task<List<DoctorRegisterShowDto>> GetAllDoctorRegistration()
        {
            try
            {
             var list = await _authDataDbContext.doctorTable.Include(x => x.authuserModel)
                .Select(d => new DoctorRegisterShowDto
                {
                   // issme adha property ko authusermodel se le rah hai jo doctorTable me realationship hai uske throw. 
                    Name = d.authuserModel.Name,
                    Email = d.authuserModel.Email,
                    Password = d.authuserModel.PasswordHash,
                    PhoneNumber = d.authuserModel.PhoneNumber,
                    Address = d.authuserModel.Address,
                    Adharnumber = d.authuserModel.AdharNo,
                    Role = new List<string> { "Doctor" },
                    //aur adha property doctor table me hai wah se mil rah hai.
                    Qualification = d.Qualification,
                    Department = d.Department,
                    Availability = d.Availability
                }).ToListAsync();
              return list;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<PatientRegisterShowDtos>> GetAllPatientRegistration()
        {
            try
            {
               var list = await _authDataDbContext.patientTable.Include(x => x.Doctor).Include(x => x.authuserModel)
                 .Select(x => new PatientRegisterShowDtos 
                 {
                     Name = x.authuserModel.Name,
                     Email = x.authuserModel.Email,
                     Password = x.authuserModel.PasswordHash,
                     PhoneNumber = x.authuserModel.PhoneNumber,
                     Address = x.authuserModel.Address,
                     Adharnumber = x.authuserModel.AdharNo,
                     Role = new List<string> { "Patient" },

                     DoctorId = x.Doctor.D_id,

                     EmergencyContact = x.EmergencyContact,
                     BloodGroup = x.BloodGroup,
                     MedicalHistory = x.MedicalHistory

                 }).ToListAsync();
              return list;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<AdminRegisterShowDto>> GetAllAdminRegistration()
        {
            try
            {
              var list = await _authDataDbContext.AdminTable.Include(x => x.authuserModel)
                .Select(x => new AdminRegisterShowDto
                {
                    Name = x.authuserModel.Name,
                    Email = x.authuserModel.Email,
                    Password = x.authuserModel.PasswordHash,
                    PhoneNumber = x.authuserModel.PhoneNumber,
                    Address = x.authuserModel.Address,
                    Adharnumber = x.authuserModel.AdharNo,
                    Role = new List<string> { "Admin" },

                    HospitalLicense = x.HospitalLicense,
                    Owner = x.Owner,
                    HospitalName = x.HospitalName

                }).ToListAsync();
              return list;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<NurseRegisterShowDto>> GetAllNurseRegistration()
        {
            try
            {
                var list = await _authDataDbContext.nurcesTable.Include(x => x.authuserModel).Include(x=>x.Doctor)
               .Select(x => new NurseRegisterShowDto
               {
                   Name = x.authuserModel.Name,
                   Email = x.authuserModel.Email,
                   Password = x.authuserModel.PasswordHash,
                   PhoneNumber = x.authuserModel.PhoneNumber,
                   Address = x.authuserModel.Address,
                   Adharnumber = x.authuserModel.AdharNo,
                   Role = new List<string> { "Nurse" },

                   D_id = x.Doctor.D_id,
                   NurseType = x.NurseType,
                   ShiftTime = x.ShiftTime,
                   AssignedWard = x.AssignedWard,
                   ExperienceInYears = x.ExperienceInYears
                  

               }).ToListAsync();
                return list;
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);    
            }
        }

        public async Task<List<ReceptionistRegisterShowDto>> GetAllReceptionistRegistration()
        {
            try
            {
                var list = await _authDataDbContext.ReceptionistTable.Include(x => x.AuthUser)
               .Select(x => new ReceptionistRegisterShowDto
               {   
                   Name = x.AuthUser.Name,
                   Email = x.AuthUser.Email,
                   Password = x.AuthUser.PasswordHash,
                   PhoneNumber = x.AuthUser.PhoneNumber,
                   Address = x.AuthUser.Address,
                   Adharnumber = x.AuthUser.AdharNo,
                   Role = new List<string> { "Receptionist" },

                   Gender = x.Gender,
                   JoiningDate = x.JoiningDate,
                   Qualification = x.Qualification,
                   Worktime = x.Worktime,
               }).ToListAsync();
                return list;
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }

        //  Forgot Password
        // Temporary memory storage for OTPs
        private static Dictionary<string, (string Otp, DateTime Expiry)> _otpStorage = new();
        public async Task<string> ForgotPassword(ForgotPasswordDtos forgotPasswordDtos)
        {
            var user = await _userManagermodel.FindByEmailAsync(forgotPasswordDtos.Email);
            if (user == null)
            {
                return "User not found.";
            }

            // OTP Generate (6-digit random)
            var otp = new Random().Next(100000, 999999).ToString();
            _otpStorage[user.Email] = (otp, DateTime.UtcNow.AddMinutes(5));  //otp 5 minute me expire ho jayegi.
            try
            {
                await _emailService.SendEmailAsync(
                    forgotPasswordDtos.Email,
                    "Reset Password",
                    $"Your OTP for password reset is <b>{otp}</b>. It will expire in 5 minutes."
                );

            }
            catch (Exception ex)
            {
                return $"Failed to send email: {ex.Message}";
            }
            return "OTP has been sent to your registered email.";
        }

        // Reset Password
        public async Task<string> ResetPassword(ResetPasswordDtos resetPasswordDtos)
        {
            var user = await _userManagermodel.FindByEmailAsync(resetPasswordDtos.Email);
            if (user == null)
            {
                return "User not found.";
            }
            // check if otp exists
            if (!_otpStorage.TryGetValue(user.Email, out var otpdata)) 
            {
                return "No OTP found. Please request again.";
            }

            // Validate OTP
            if (otpdata.Otp != resetPasswordDtos.Otp) 
            {
                return "Invalid OTP.";
            }

            // otp expire time 
            if (DateTime.UtcNow > otpdata.Expiry) 
            {
               return "OTP expired. Please request again.";
            }

            // Generate reset token internally
            var resetToken = await _userManagermodel.GeneratePasswordResetTokenAsync(user);

            // Reset password
            var result = await _userManagermodel.ResetPasswordAsync(user, resetToken, resetPasswordDtos.NewPassword);
            if (!result.Succeeded)
            {
                return "Failed to reset password.";
            }

            // Remove OTP from memory
            _otpStorage.Remove(user.Email);

            return "Password has been reset successfully.";
        }
    }
}