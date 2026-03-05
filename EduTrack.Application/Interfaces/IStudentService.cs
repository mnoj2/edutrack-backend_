using EduTrack.Application.Dtos;
using EduTrack.Domain.Entities;

namespace EduTrack.Application.Interfaces {
    public interface IStudentService {

        Task<List<Student>?> GetStudentsAsync();
        Task<int?> GetStudentsCountAsync();
        Task<string?> AddStudentAsync(StudentDto student);
        Task<string?> DeleteStudentAsync(string email);
    }
}
