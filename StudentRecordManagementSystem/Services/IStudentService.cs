using StudentRecordManagementSystem.Models;

namespace StudentRecordManagementSystem.Services
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        Student GetStudentByRollNo(string rollNo);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
    }
}
