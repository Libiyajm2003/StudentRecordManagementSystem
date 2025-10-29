using Microsoft.AspNetCore.Mvc;
using StudentRecordManagementSystem.Models;
using StudentRecordManagementSystem.Services;

namespace StudentRecordManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        // ✅ Display all student records (for Invigilator) or personal record (for Student)
        public IActionResult Index()
        {
            string role = HttpContext.Session.GetString("Role");

            if (role == "Invigilator")
            {
                var students = _service.GetAllStudents();
                return View(students);
            }
            else if (role == "Student")
            {
                var username = HttpContext.Session.GetString("Username");

                // For students, use username or RollNumber mapping
                var student = _service.GetStudentByRollNo(username);

                if (student == null)
                {
                    ViewBag.Message = "Record not found!";
                    return View(new List<Student>());
                }

                // Return student in list format so same Index view can be reused
                return View(new List<Student> { student });
            }

            return RedirectToAction("Login", "Account");
        }

        // ✅ Add new student (Invigilator only)
        [HttpPost]
        public IActionResult Add(Student s)
        {
            string role = HttpContext.Session.GetString("Role");
            if (role != "Invigilator")
                return Unauthorized();

            _service.AddStudent(s);
            return RedirectToAction("Index");
        }

        // Update student marks (Invigilator only)
        [HttpPost]
        public IActionResult Update(Student s)
        {
            string role = HttpContext.Session.GetString("Role");
            if (role != "Invigilator")
                return Unauthorized();

            _service.UpdateStudent(s);
            return RedirectToAction("Index");
        }

        // Delete student record (Invigilator only)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            string role = HttpContext.Session.GetString("Role");
            if (role != "Invigilator")
                return Unauthorized();

            _service.DeleteStudent(id);
            return RedirectToAction("Index");
        }

        // Student’s “My Record” page (Student only)
        public IActionResult MyRecord()
        {
            string role = HttpContext.Session.GetString("Role");
            if (role != "Student")
                return Unauthorized();

            var username = HttpContext.Session.GetString("Username");

            // ✅ Get student record using Username = RollNumber (e.g., 00001)
            var student = _service.GetAllStudents().FirstOrDefault(s => s.RollNumber == username);

            if (student == null)
            {
                ViewBag.Error = $"No student found for Roll Number {username}";
                return View("MyRecordNotFound");
            }

            return View(student);
        }
    }
}
