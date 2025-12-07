using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Task3.Models;

namespace Task3.Repositories
{
    public class DeviceRepository
    {
        private readonly string connectionString;

        public DeviceRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;

            if (TestConnection())
            {
                Console.WriteLine("✅ Database connected successfully!");
            }
            else
            {
                Console.WriteLine("❌ Failed to connect to the database!");
            }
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
        public List<Device> GetAllDevices()
        {
            var devices = new List<Device>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name FROM Device";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        devices.Add(new Device
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }

            return devices;
        }

        public void AddDevice(Device device)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Device (Name) VALUES (@Name)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", device.Name);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateDevice(Device device)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Device SET Name = @Name WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", device.Name);
                cmd.Parameters.AddWithValue("@Id", device.Id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
