using ResultAnalysisSystem.Application.DTOs.Auth;

namespace ResultAnalysisSystem.Application.Contracts;

public interface IAuthService
{
    LoginResponseDto? Login(LoginDto loginDto);
}