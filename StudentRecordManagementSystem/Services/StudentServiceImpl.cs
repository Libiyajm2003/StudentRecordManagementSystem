using StudentRecordManagementSystem.Models;
using System.Data;
using System.Data.SqlClient;

namespace StudentRecordManagementSystem.Services
{
        public class StudentServiceImpl : IStudentService
        {
            private readonly string _connectionString;
            public StudentServiceImpl(IConfiguration config)
            {
                _connectionString = config.GetConnectionString("MVCConnectionString");
            }

            public List<Student> GetAllStudents()
            {
                var list = new List<Student>();
                using SqlConnection con = new SqlConnection(_connectionString);
                SqlCommand cmd = new SqlCommand("sp_GetAllStudents", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Student
                    {
                        Id = (int)dr["Id"],
                        RollNumber = dr["RollNumber"].ToString(),
                        Name = dr["Name"].ToString(),
                        Maths = (int)dr["Maths"],
                        Physics = (int)dr["Physics"],
                        Chemistry = (int)dr["Chemistry"],
                        English = (int)dr["English"],
                        Programming = (int)dr["Programming"]
                    });
                }
                return list;
            }

            public Student GetStudentByRollNo(string rollNo)
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                SqlCommand cmd = new SqlCommand("sp_GetStudentByRollNo", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RollNumber", rollNo);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new Student
                    {
                        Id = (int)dr["Id"],
                        RollNumber = dr["RollNumber"].ToString(),
                        Name = dr["Name"].ToString(),
                        Maths = (int)dr["Maths"],
                        Physics = (int)dr["Physics"],
                        Chemistry = (int)dr["Chemistry"],
                        English = (int)dr["English"],
                        Programming = (int)dr["Programming"]
                    };
                }
                return null;
            }

            public void AddStudent(Student s)
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                SqlCommand cmd = new SqlCommand("sp_AddStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Maths", s.Maths);
                cmd.Parameters.AddWithValue("@Physics", s.Physics);
                cmd.Parameters.AddWithValue("@Chemistry", s.Chemistry);
                cmd.Parameters.AddWithValue("@English", s.English);
                cmd.Parameters.AddWithValue("@Programming", s.Programming);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            public void UpdateStudent(Student s)
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                SqlCommand cmd = new SqlCommand("sp_UpdateStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", s.Id);
                cmd.Parameters.AddWithValue("@Maths", s.Maths);
                cmd.Parameters.AddWithValue("@Physics", s.Physics);
                cmd.Parameters.AddWithValue("@Chemistry", s.Chemistry);
                cmd.Parameters.AddWithValue("@English", s.English);
                cmd.Parameters.AddWithValue("@Programming", s.Programming);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            public void DeleteStudent(int id)
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                SqlCommand cmd = new SqlCommand("sp_DeleteStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

