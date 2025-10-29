using StudentRecordManagementSystem.Models;

namespace StudentRecordManagementSystem.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
        Student GetStudentByRollNo(string rollNo);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
    }
}
