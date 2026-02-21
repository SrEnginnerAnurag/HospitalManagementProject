using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HospitalmanagementProjectAuthenticationApi.DataDbContextFolder;
using HospitalmanagementProjectAuthenticationApi.ModelFolder;
using HospitalmanagementProjectAuthenticationApi.ModelFolder.DtosFolder;
using HospitalmanagementProjectAuthenticationApi.RepoFolder.ServiceFolder;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace HospitalmanagementProjectAuthenticationApi.RepoFolder
{
    public class AuthService:IAuthService
    {
        private readonly AuthDbContext _authDbContext; // : Ye aapka database context hai jisme users ka table hoga.
        private readonly UserManager<AuthUserModel> _userManager; //   problem ye hai: Password hash karna, token generation, email confirmation, login logic  UserManager in sab cheezon ko automatically aur securely handle karta hai
        private readonly RoleManager<IdentityRole> _roleManager; //Ye roles handle karne ke liye hota hai (Admin, Doctor, etc.) 
        private readonly SignInManager<AuthUserModel> _signInManager;

        private readonly string? _jwtKey;
        private readonly string? _jwtIssuer;
        private readonly string? _jwtAudience;
        //private readonly int? _jwtExpiry;


        //In teen services ko constructor se inject kiya gaya hai (Dependency Injection).
        public AuthService(AuthDbContext authDbContext, UserManager<AuthUserModel> userManager, RoleManager<IdentityRole> roleManager , SignInManager<AuthUserModel> signInManager , IConfiguration configuration )
        {
            _authDbContext = authDbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;

            _jwtKey = configuration["JWT :Key"];
            _jwtIssuer = configuration["JWT : Issuer"];
            _jwtAudience = configuration["JWT : Audience"];
            //_jwtExpiry = int.Parse(configuration["JWT : ExpiryMinutes"]);
            
        }

        public async Task<string> CreateResistrationUSer(RagistrationDtos ragistrationDtos)
        {
            try
            {
                if (ragistrationDtos == null)
                {
                    throw new Exception("User data is null");
                }
                var existingUser = await _userManager.FindByEmailAsync(ragistrationDtos.Email);
                if (existingUser != null)
                {
                    throw new ArgumentException("User already exist with this email");
                }
                var user = new AuthUserModel()
                {
                    Email = ragistrationDtos.Email,
                    UserName = ragistrationDtos.Email,
                    PhoneNumber = ragistrationDtos.PhoneNumber,
                    Name = ragistrationDtos.Name,
                    Address = ragistrationDtos.Address,
                    PortNumber = ragistrationDtos.PostalCode,
                    Role = ragistrationDtos.Role

                };
                var result = await _userManager.CreateAsync(user, ragistrationDtos.Password);
                if (!result.Succeeded)
                {
                    throw new Exception("Ragistration Faild.");
                }
                return "User Created Successfully";
            }
            catch (Exception ex)
            {
                throw new Exception("Registration failed: " +
                    (ex.InnerException != null ? ex.InnerException.Message : ex.Message));
            }


            //------------------------=============================================-----------------------------
            //try
            //{
            //    //Pehle check kar rahe hain ki ragistrationDtos (jo frontend se aata hai) null toh nahi hai.
            //    if (ragistrationDtos == null)
            //    {
            //        throw new Exception("User data is null");
            //    }

            //    //Phir check kar rahe hain ki kya user already exist karta hai is email se.
            //    var existingUser = await _userManager.FindByEmailAsync(ragistrationDtos.Email);
            //    if (existingUser != null)
            //    {
            //        throw new ArgumentException("User already exist with this email");
            //    }

            //    // ek tarah se manual mapping kar rahe hai. 
            //    /*
            //        ragistrationDtos = Client (jaise frontend, Postman) se aane wala data container, Lekin yeh sirf DTO hai, directly database me save nahi ho sakta.

            //      To save user in database, aapko DTO ko AuthModel me convert karna padta hai.
            //       Isliye hum yeh karte hain:

            //     */
            //    AuthModel user = new()
            //    {
            //        Name = ragistrationDtos.Name,
            //        UserName = ragistrationDtos.Email,
            //        Email = ragistrationDtos.Email,
            //        Address = ragistrationDtos.Address,
            //        NormalizedEmail = ragistrationDtos.Email.ToUpper(),
            //        PhoneNumber = ragistrationDtos.PhoneNumber,
            //        PortNumber = ragistrationDtos.PostalCode,
            //        Role = ragistrationDtos.Role,


            //    };

            //    /*
            //                 Operation                     	                  Description
            //      CreateAsync(user, password)                        	Naya user banata hai + password hash karta hai
            //      FindByEmailAsync(email)                           	Email se user find karta hai
            //      CheckPasswordAsync(user, pwd)                     	Password verify karta hai
            //      AddToRoleAsync(user, "Admin")                     	User ko role assign karta hai
            //      DeleteAsync(user)	                                    User ko delete karta hai


            //           Without using {_userManager} :
            //       i) Password hash nahi kar sakte.
            //       ii) Identity tables me user save nahi kar sakte.
            //       iii) Role assign nahi kar sakte.

            //      Note : Agar aap ek normal table (jaise Product, Customer, Order) save kar rahe ho to SaveChanges() use hota hai.
            //                      But jab baat ho authentication/registration ki, to UserManager hi use karo.
            //      kyuki--> 
            //               Password ko securely hash karta hai.
            //               Identity tables me user ko save karta hai.
            //               Success ya failure ka result return karta hai (errors ke saath).

            //     */
            //    var result = await _userManager.CreateAsync(user, ragistrationDtos.Password);
            //    if (result.Succeeded)
            //    {
            //        var createdUser = _authDbContext.AuthModelTable.FirstOrDefault(x => x.UserName == ragistrationDtos.Email);
            //        AuthUserDtos userDto = new()
            //        {
            //            Name = createdUser.Name,
            //            Email = createdUser.Email,
            //            Address = createdUser.Address,
            //            PhoneNumber = createdUser.PhoneNumber

            //        };

            //    }
            //    return "Registration Successfully.";
            //}

            //catch (Exception ex)
            //{
            //    throw new Exception(ex.Message);
            //}



        }




        public async Task<string> UserLogin(LoginDtos loginDtos)
        {
            //Email Check
            var user = await _userManager.FindByEmailAsync(loginDtos.Email);
            if (user == null)
            {
                throw new Exception("Invalid UserName.");
            }

            //password Check
            var result = await _signInManager.CheckPasswordSignInAsync(user , loginDtos.Password, false);
            if (!result.Succeeded)
            {
                throw new Exception("Invalid Password.");
            }

            var authUserModel = new AuthUserModel
            {
                Email = user.Email,
                UserName = user.UserName
            };

            //var token = GenerateJWTToken(authUserModel);
            var token = GenerateJwtToken(user);
            return token;

        }

        //private string GenerateJWTToken(AuthUserModel authUserModel)
        //{
        //    return "sgdgsdgsgdsdg";
        //}

        private string GenerateJwtToken(AuthUserModel authUserModel)
        {
            var Claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub ,authUserModel.Id),
                new Claim(JwtRegisteredClaimNames.Email , authUserModel.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("Name" , authUserModel.Name)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var Creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(claims: Claims);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }
    
}
