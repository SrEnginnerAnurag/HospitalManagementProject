using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HospitalAllModel;
using JwtAuthenticationWebApi.DtosFolder;
using JwtAuthenticationWebApi.RepoFolder.ServiceFolder;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace JwtAuthenticationWebApi.RepoFolder
{
    public class JwtTokenGenratorsService : IJwtTokenGenratorsService
    {
        private readonly JwtOptions _jwtOptions;

        public JwtTokenGenratorsService(IOptions<JwtOptions> options)
        {
            _jwtOptions = options.Value ?? throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrEmpty(_jwtOptions.Secret))
            {
                throw new Exception("JWT Secret is not configured properly!");
            }
        }

        public string GenerateToken(AuthUserModel authUserModel, IEnumerable<string> roles)
        {  
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email, authUserModel.Email),
                new Claim(JwtRegisteredClaimNames.Sub, authUserModel.Id),
                new Claim(JwtRegisteredClaimNames.Name, authUserModel.Name)
            };

            claims.AddRange(roles.Select(x => new Claim(ClaimTypes.Role, x)));

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(2),

                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}