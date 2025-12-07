using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Task3.Models;

namespace Task3.Repositories
{
    public class ClientRepository
    {
        private readonly string connectionString;

        public ClientRepository()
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

        public List<Client> GetAllClients()
        {
            var clients = new List<Client>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, Type, BirthDate FROM Client";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(new Client
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = (ClientType)reader.GetInt32(2),
                            BirthDate = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3)
                        });
                    }
                }
            }

            return clients;
        }

        public void AddClient(Client client)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Client (Name, Type, BirthDate) VALUES (@Name, @Type, @BirthDate)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", client.Name);
                cmd.Parameters.AddWithValue("@Type", (int)client.Type);
                cmd.Parameters.AddWithValue("@BirthDate", client.BirthDate.HasValue ? (object)client.BirthDate.Value : DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateClient(Client client)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Client SET Name = @Name, Type = @Type, BirthDate = @BirthDate WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", client.Name);
                cmd.Parameters.AddWithValue("@Type", (int)client.Type);
                cmd.Parameters.AddWithValue("@BirthDate", client.BirthDate.HasValue ? (object)client.BirthDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", client.Id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ClientTypeReport> GetClientTypeReport()
        {
            var reportList = new List<ClientTypeReport>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        Type,
                        COUNT(*) AS NoOfClients
                    FROM Client
                    GROUP BY Type";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int typeValue = reader.GetInt32(0);
                        string typeName = ((ClientType)typeValue).ToString();

                        reportList.Add(new ClientTypeReport
                        {
                            Type = typeName,
                            NoOfClients = reader.GetInt32(1)
                        });
                    }
                }
            }

            return reportList;
        }

   

    
    }
}
