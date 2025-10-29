using StudentRecordManagementSystem.Models;
using System.Data.SqlClient;

namespace StudentRecordManagementSystem.Services
{
    public class UserServiceImpl:IUserService
    {
        private readonly string _connectionString;

        public UserServiceImpl(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MVCConnectionString");
        }

        public User Login(string username, string password)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new User
                {
                    UserId = (int)dr["UserId"],
                    Username = dr["Username"].ToString(),
                    Password = dr["Password"].ToString(),
                    Role = dr["Role"].ToString()
                };
            }
            return null;
        }
    }
}
