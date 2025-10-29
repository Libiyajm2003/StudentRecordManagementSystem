using StudentRecordManagementSystem.Models;
using System.Data.SqlClient;

namespace StudentRecordManagementSystem.Repositories
{
    public class UserRepositoryImpl :IUserRepository
    {
        private readonly string _connectionString;

        public UserRepositoryImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        public User Login(string username, string password)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            con.Open();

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
