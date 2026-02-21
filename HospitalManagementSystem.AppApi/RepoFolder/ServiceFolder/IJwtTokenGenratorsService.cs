using HospitalAllModel;

namespace JwtAuthenticationWebApi.RepoFolder.ServiceFolder
{
    public interface IJwtTokenGenratorsService
    {
        string GenerateToken(AuthUserModel authUserModel ,IEnumerable<string> roles);
    }
}
