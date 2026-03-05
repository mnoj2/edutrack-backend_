using EduTrack.Application.Dtos;
using EduTrack.Application.Interfaces;
using EduTrack.Domain.Entities;
using EduTrack.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace EduTrack.Application.Services {
    public class StudentService : IStudentService {

        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository studentRepository, ILogger<StudentService> logger) {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        public async Task<List<Student>?> GetStudentsAsync() {
            return await _studentRepository.GetAllAsync();
        }

        public async Task<int?> GetStudentsCountAsync() {
            var students = await _studentRepository.GetAllAsync();
            return students.Count;
        }

        public async Task<string?> AddStudentAsync(StudentDto student) {
            var existing = await _studentRepository.GetByEmailAsync(student.Email);
            if(existing != null)
                return null;

            var students = await _studentRepository.GetAllAsync();
            var newStudent = new Student {
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                Gender = student.Gender,
                MobileNumber = student.MobileNumber,
                Course = student.Course,
                TermsAccepted = student.TermsAccepted
            };

            await _studentRepository.AddStudentAsync(newStudent);
            return "Student added successfully";
        }

        public async Task<string?> DeleteStudentAsync(string email) {
            var existing = await _studentRepository.GetByEmailAsync(email);
            if(existing == null)
                return null;

            await _studentRepository.DeleteStudentAsync(email);
            return "Student deleted successfully";
        }
    }

}
