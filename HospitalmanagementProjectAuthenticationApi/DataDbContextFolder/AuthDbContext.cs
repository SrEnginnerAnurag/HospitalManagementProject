using HospitalmanagementProjectAuthenticationApi.ModelFolder;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HospitalmanagementProjectAuthenticationApi.DataDbContextFolder
{
    public class AuthDbContext:IdentityDbContext<AuthUserModel>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options): base(options)
        {

        }

        public DbSet<AuthUserModel> AuthModelTable { get; set; }

    }
}
