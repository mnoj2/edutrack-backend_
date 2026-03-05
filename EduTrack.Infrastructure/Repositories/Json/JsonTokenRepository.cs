using EduTrack.Domain.Entities;
using EduTrack.Domain.Interfaces;
using EduTrack.Infrastructure.Helpers;
using Microsoft.Extensions.Configuration;

namespace EduTrack.Infrastructure.Repositories.Json {
    public class JsonTokenRepository : ITokenRepository {

        private readonly string _userFilePath;

        public JsonTokenRepository(IConfiguration config) {
            string baseDir = AppContext.BaseDirectory;
            string relativePath = config.GetValue<string>("FilePath:User") ?? throw new Exception("User path not configured");
            _userFilePath = Path.Combine(baseDir, relativePath);
        }

        public async Task<User?> GetUserByIdAsync(Guid userId) {

            var users = await FileHelper.ReadFromJsonAsync<List<User>>(_userFilePath) ?? new List<User>();
            var user_ = users.FirstOrDefault(u => u.Id == userId);
            return user_;
        }

        public async Task StoreRefreshTokenAsync(User user) {

            var users = await FileHelper.ReadFromJsonAsync<List<User>>(_userFilePath) ?? new List<User>();

            var userInFile = await GetUserByIdAsync(user.Id);

            if(userInFile != null) {
                userInFile.RefreshToken = user.RefreshToken;
                userInFile.RefreshTokenExpiryTime = user.RefreshTokenExpiryTime;
                await FileHelper.WriteToJsonAsync(_userFilePath, users);
            }
        }
    }

}
