using EduTrack.Domain.Entities;

namespace EduTrack.Domain.Interfaces {
    public interface ITokenRepository {
        Task StoreRefreshTokenAsync(User user);
        Task<User?> GetUserByIdAsync(Guid userId);
    }
}
