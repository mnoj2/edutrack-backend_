using EduTrack.Application.Dtos;

namespace EduTrack.Application.Interfaces {
    public interface IAuthService {
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<string?> RegisterAsync(UserDto request);
    }
}
