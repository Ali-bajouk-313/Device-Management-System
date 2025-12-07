using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace Task3.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string connectionString;

        public UserRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;
        }

        public bool IsValidUser(string username, string hashedPassword)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Password FROM Users WHERE Username = @Username";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    var dbHashedPassword = cmd.ExecuteScalar() as string;

                    if (dbHashedPassword == null)
                        return false;

                    return dbHashedPassword == hashedPassword;
                }
            }
        }
        public void HashAllPlainPasswords()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Select all users with their current passwords
                string selectSql = "SELECT Id, Password FROM Users";
                using (var selectCmd = new SqlCommand(selectSql, conn))
                {
                    using (var reader = selectCmd.ExecuteReader())
                    {
                        var users = new List<(int Id, string Password)>();

                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string password = reader.GetString(1);
                            users.Add((id, password));
                        }
                        reader.Close();

                        foreach (var user in users)
                        {
                            // Hash the plain-text password
                            string hashedPassword = ComputeSha256Hash(user.Password);

                            // Update the password in DB to hashed version
                            string updateSql = "UPDATE Users SET Password = @Password WHERE Id = @Id";
                            using (var updateCmd = new SqlCommand(updateSql, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@Password", hashedPassword);
                                updateCmd.Parameters.AddWithValue("@Id", user.Id);
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }
        public bool ValidateAndAutoFixPassword(string username, string hashedInput, string rawInput)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Password FROM Users WHERE Username = @Username";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        int userId = reader.GetInt32(0);
                        string dbPassword = reader.GetString(1);

                        // If DB password matches hashedInput → already hashed
                        if (dbPassword == hashedInput)
                            return true;

                        // If DB password equals raw input (meaning it's plain) → hash & update
                        if (dbPassword == rawInput)
                        {
                            reader.Close();
                            string updateSql = "UPDATE Users SET Password = @Password WHERE Id = @Id";
                            using (var updateCmd = new SqlCommand(updateSql, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@Password", hashedInput);
                                updateCmd.Parameters.AddWithValue("@Id", userId);
                                updateCmd.ExecuteNonQuery();
                            }

                            return true; // now it's valid
                        }

                        // If neither, invalid login
                        return false;
                    }
                }
            }
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

    }
}
