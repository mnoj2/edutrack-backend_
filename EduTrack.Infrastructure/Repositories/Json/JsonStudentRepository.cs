using EduTrack.Domain.Entities;
using EduTrack.Domain.Interfaces;
using EduTrack.Infrastructure.Helpers;
using Microsoft.Extensions.Configuration;

namespace EduTrack.Infrastructure.Repositories.Json {
    public class JsonStudentRepository : IStudentRepository {

        private readonly string _filePath;

        public JsonStudentRepository(IConfiguration config) {
            string baseDir = AppContext.BaseDirectory;
            string relativePath = config.GetValue<string>("FilePath:User") ?? throw new Exception("User path not configured");
            _filePath = Path.Combine(baseDir, relativePath);
        }

        public async Task<List<Student>> GetAllAsync() {
            return await FileHelper.ReadFromJsonAsync<List<Student>>(_filePath) ?? [];
        }

        public async Task<Student?> GetByEmailAsync(string email) {
            var students = await GetAllAsync();
            return students.FirstOrDefault(s => s.Email.Equals(email));
        }

        public async Task AddStudentAsync(Student student) {
            var students = await GetAllAsync();
            student.Id = students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;
            students.Add(student);
            await FileHelper.WriteToJsonAsync(_filePath, students);
        }


        public async Task DeleteStudentAsync(string email) {
            var students = await GetAllAsync();
            students.RemoveAll(s => s.Email.Equals(email));
            await FileHelper.WriteToJsonAsync(_filePath, students);
        }
    }

}
