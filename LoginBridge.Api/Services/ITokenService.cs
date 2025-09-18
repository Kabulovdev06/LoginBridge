using LoginBridge.Api.Dtos;

namespace LoginBridge.Api.Services
{
    public interface ITokenService
    {
        string GenerateToken(UserTokenDto tokenDto);
    }
}
