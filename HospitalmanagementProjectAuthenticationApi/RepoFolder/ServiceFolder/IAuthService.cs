using HospitalmanagementProjectAuthenticationApi.ModelFolder.DtosFolder;

namespace HospitalmanagementProjectAuthenticationApi.RepoFolder.ServiceFolder
{
    public interface IAuthService
    {
        Task<string> CreateResistrationUSer(RagistrationDtos ragistrationDtos);
        Task<string> UserLogin(LoginDtos loginDtos );
    }
}
