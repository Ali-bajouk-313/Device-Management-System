using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Task3.Models;

namespace Task3.Repositories
{
    public class PhoneRepository
    {
        private readonly string connectionString;

        public PhoneRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;

            if (TestConnection())
                Console.WriteLine("✅ Database connected successfully!");
            else
                Console.WriteLine("❌ Failed to connect to the database!");
        }

        public bool TestConnection()
        {
            try
            {
                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();
                    con.Close();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Phone> GetAllPhones()
        {
            var phones = new List<Phone>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT p.Id, p.Number, p.DeviceId, d.Name as DeviceName
                    FROM PhoneNumber p
                    LEFT JOIN Device d ON p.DeviceId = d.Id";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        phones.Add(new Phone
                        {
                            Id = reader.GetInt32(0),
                            Number = reader.GetString(1),
                            DeviceId = reader.GetInt32(2),
                            Device = new Device
                            {
                                Id = reader.GetInt32(2),
                                Name = reader.IsDBNull(3) ? "" : reader.GetString(3)
                            }
                        });
                    }
                }
            }

            return phones;
        }

        public void AddPhone(Phone phone)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO PhoneNumber (Number, DeviceId) VALUES (@Number, @DeviceId)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Number", phone.Number);
                cmd.Parameters.AddWithValue("@DeviceId", phone.DeviceId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePhone(Phone phone)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE PhoneNumber SET Number = @Number, DeviceId = @DeviceId WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Number", phone.Number);
                cmd.Parameters.AddWithValue("@DeviceId", phone.DeviceId);
                cmd.Parameters.AddWithValue("@Id", phone.Id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
