
using ApplicationDbContextLib;

using HospitalAllModel;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder;
//using JwtAuthenticationWebApi.AuthoriseButtonFolder;

//using JwtAuthenticationWebApi.AuthDataFolder;
using JwtAuthenticationWebApi.DtosFolder;
using JwtAuthenticationWebApi.RepoFolder;
using JwtAuthenticationWebApi.RepoFolder.ServiceFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.AppApi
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



            // 1. Database 
            builder.Services.AddDbContext<HospitalDbContext>(res =>
            {
                res.UseSqlServer(builder.Configuration.GetConnectionString("dbcs"),
                    x=> x.MigrationsAssembly("JwtAuthenticationWebApi"));
            });

            //  2. Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtTokenGenratorsService, JwtTokenGenratorsService>();

            // for the email notification service, we will add it later.
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddScoped<IEmailService, EmailService>();

            //  3. Identity
            builder.Services.AddIdentity<AuthUserModel, IdentityRole>(options =>
            {
                //ye password create karte time  jo condition hota usko hata diye hai.
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 1;
                options.Password.RequiredUniqueChars = 0;
            })
                .AddEntityFrameworkStores<HospitalDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin(); // kisi bhi port per chalega.
                    policy.AllowAnyMethod(); // kisi bhi method ko acchess do. 
                    policy.AllowAnyHeader(); // kuchh bhi header me likhu use allow kardo.
                });
            });

            //  4. JWT Options  
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("ApiSettings:JwtOptions"));

            //  5. Swagger + Controllers
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAll");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
