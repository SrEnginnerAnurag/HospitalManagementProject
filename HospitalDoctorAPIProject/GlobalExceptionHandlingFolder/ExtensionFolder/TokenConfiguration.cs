using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace HospitalApplicationAPIProject.GlobalExceptionHandlingFolder.ExtensionFolder
{
    public static class TokenConfiguration
    {

        /*
         
         Yeh code likhne ka purpose hai JWT token ke through secure authentication setup karna.

            Swagger me Authorize button enable karna.

            Configuration values (Secret, Issuer, Audience) ko appsettings.json se lena.

            Token validation parameters set karna.

            Isse aapki API secure ho jaati hai, aur Swagger UI se test bhi asaani se hota hai. 

        */

        public static WebApplicationBuilder AddTokenConfiguration(this WebApplicationBuilder app)
        {
            app.Services.AddSwaggerGen(option => 
            {
                //Swagger mein ek Authorize button show karne ke liye, taaki hum token ke saath request bhej sakein.
                option.AddSecurityDefinition(name: JwtBearerDefaults.AuthenticationScheme, securityScheme: new OpenApiSecurityScheme
                {
                     Name = "Authorization",
                     Description = "Enter the Bearer Authorization string as follows:'Bearer Genrated-JWT-TOken'",
                     In = ParameterLocation.Header,
                     Type = SecuritySchemeType.ApiKey,
                     Scheme = "Bearer"
                });

                // isska matalb hai ki swagger per Authorise Button me Bearer aur token dalana jaruri hai tabhi access milega.
                option.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                   {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = JwtBearerDefaults.AuthenticationScheme,
                        }
                    },new string[]{ }
                   }
                });

            });

            var setting = app.Configuration.GetSection("ApiSettings"); // (appsettings.json) se JWT ke settings (secret key, issuer, audience) nikalta hai
            var secret = setting.GetValue<string>("Secret");
            var issuer = setting.GetValue<string>("Issuer");
            var audiance = setting.GetValue<string>("Audience");
            var key = Encoding.ASCII.GetBytes(secret);  // Ye line secret key ko byte array mein convert karti hai, taaki JWT token signature ko verify kiya ja sake. Agar key match nahi hoti, token invalid maana jata hai.

            //Yeh API ko batata hai ke JWT token valid hai ya nahi check kaise kare:
            app.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; // Jab bhi user koi protected endpoint access karega (jisme [Authorize] laga ho), to system JWT token se hi check kare.
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; //Jab unauthorized user request kare (jaise token missing ho), to usko JWT challenge diya jaye — yani response mein 401 Unauthorized diya jaye.
            }).AddJwtBearer(x => 
            {
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,                   //	Signature check kare
                    IssuerSigningKey = new SymmetricSecurityKey(key),  //	Kya key use hui token generate karne mein
                    ValidateIssuer = true,                             //	Issuer match karna (server ne banaya ya nahi)   
                    ValidIssuer = issuer,
                    ValidateAudience = true,                            //	Audience match karna (client jiske liye token hai)
                    ValidAudience = audiance,

                };
            });

            return app;

        }
    }
}
