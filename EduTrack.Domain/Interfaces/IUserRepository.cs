using EduTrack.Domain.Entities;

namespace EduTrack.Domain.Interfaces {
    public interface IUserRepository {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByUsernameAsync(string username);
        Task AddUserAsync(User user);
    }
}
