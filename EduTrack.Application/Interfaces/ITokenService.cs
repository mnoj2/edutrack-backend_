using EduTrack.Application.Dtos;
using EduTrack.Domain.Entities;

namespace EduTrack.Application.Interfaces {
    public interface ITokenService {
        public string CreateToken(User user);
        public Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request);
        public Task<string> GenerateAndStoreRefreshTokenAsync(User user);
    }
}
