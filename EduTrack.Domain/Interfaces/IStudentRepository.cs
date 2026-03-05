using EduTrack.Domain.Entities;

namespace EduTrack.Domain.Interfaces {
    public interface IStudentRepository {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByEmailAsync(string email);
        Task AddStudentAsync(Student student);
        Task DeleteStudentAsync(string email);
    }
}
