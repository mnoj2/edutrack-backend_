using EduTrack.Domain.Entities;
using EduTrack.Domain.Interfaces;
using EduTrack.Infrastructure.Helpers;
using Microsoft.Extensions.Configuration;

namespace EduTrack.Infrastructure.Repositories.Json {
    public class JsonUserRepository : IUserRepository {

        private readonly string _filePath;

        public JsonUserRepository(IConfiguration config) {
            string baseDir = AppContext.BaseDirectory;
            string relativePath = config.GetValue<string>("FilePath:User") ?? throw new Exception("User path not configured");
            _filePath = Path.Combine(baseDir, relativePath);
        }

        public async Task<List<User>> GetAllAsync() {
            return await FileHelper.ReadFromJsonAsync<List<User>>(_filePath) ?? new List<User>();
        }

        public async Task<User?> GetByUsernameAsync(string username) {
            var users = await GetAllAsync();
            return users.FirstOrDefault(u => u.Username == username);
        }

        public async Task AddUserAsync(User user) {
            var users = await GetAllAsync();
            users.Add(user);
            await FileHelper.WriteToJsonAsync(_filePath, users);
        }
    }

}
