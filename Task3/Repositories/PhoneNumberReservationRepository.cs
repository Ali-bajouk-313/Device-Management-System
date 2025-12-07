using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Task3.Models;

namespace Task3.Repositories
{
    public class PhoneNumberReservationRepository
    {
        private readonly string connectionString;

        public PhoneNumberReservationRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;
        }

        public List<PhoneNumberReservation> GetAllReservations()
        {
            var reservations = new List<PhoneNumberReservation>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT r.Id, r.ClientId, c.Name AS ClientName,
                           r.PhoneNumberId, p.Number AS PhoneNumber,
                           r.BED, r.EED
                    FROM PhoneNumberReservation r
                    JOIN Client c ON r.ClientId = c.Id
                    JOIN PhoneNumber p ON r.PhoneNumberId = p.Id";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var reservation = new PhoneNumberReservation
                        {
                            Id = reader.GetInt32(0),
                            ClientId = reader.GetInt32(1),
                            Client = new Client
                            {
                                Id = reader.GetInt32(1),
                                Name = reader.GetString(2)
                            },
                            PhoneId = reader.GetInt32(3),
                            Phone = new Phone
                            {
                                Id = reader.GetInt32(3),
                                Number = reader.GetString(4)
                            },
                            BED = reader.GetDateTime(5),
                            EED = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6)
                        };
                        reservations.Add(reservation);
                    }
                }
            }

            return reservations;
        }

        public void ReservePhoneNumber(int clientId, int phoneNumberId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var checkActiveCmd = new SqlCommand(@"
                    SELECT ClientID FROM PhoneNumberReservation
                    WHERE PhoneNumberID = @PhoneNumberID
                      AND BED <= GETDATE()
                      AND (EED IS NULL OR EED > GETDATE())", conn);

                checkActiveCmd.Parameters.AddWithValue("@PhoneNumberID", phoneNumberId);

                var existingClient = checkActiveCmd.ExecuteScalar();

                if (existingClient != null)
                {
                    int existingClientId = Convert.ToInt32(existingClient);

                    if (existingClientId == clientId)
                    {
                        throw new InvalidOperationException("❌ You have already reserved this phone number.");
                    }
                    else
                    {
                        throw new InvalidOperationException("❌ This phone number is already reserved by another client.");
                    }
                }

                var insertCmd = new SqlCommand(@"
                    INSERT INTO PhoneNumberReservation (ClientID, PhoneNumberID, BED, EED)
                    VALUES (@ClientID, @PhoneNumberID, @BED, NULL)", conn);

                insertCmd.Parameters.AddWithValue("@ClientID", clientId);
                insertCmd.Parameters.AddWithValue("@PhoneNumberID", phoneNumberId);
                insertCmd.Parameters.AddWithValue("@BED", DateTime.Now);

                insertCmd.ExecuteNonQuery();
            }
        }

        public void UnreservePhoneNumber(int clientId, int phoneNumberId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand(@"
                    UPDATE PhoneNumberReservation
                    SET EED = @Now
                    WHERE ClientID = @ClientID
                      AND PhoneNumberID = @PhoneNumberID
                      AND BED <= @Now
                      AND (EED IS NULL OR EED > @Now)", conn);

                cmd.Parameters.AddWithValue("@ClientID", clientId);
                cmd.Parameters.AddWithValue("@PhoneNumberID", phoneNumberId);
                cmd.Parameters.AddWithValue("@Now", DateTime.Now);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Phone> GetActiveReservationsByClient(int clientId)
        {
            var reservedPhones = new List<Phone>();

            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand(@"
                    SELECT p.Id, p.Number
                    FROM PhoneNumberReservation r
                    JOIN PhoneNumber p ON r.PhoneNumberID = p.Id
                    WHERE r.ClientID = @ClientID
                      AND r.BED <= GETDATE()
                      AND (r.EED IS NULL OR r.EED > GETDATE())", conn);

                cmd.Parameters.AddWithValue("@ClientID", clientId);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservedPhones.Add(new Phone
                        {
                            Id = reader.GetInt32(0),
                            Number = reader.GetString(1)
                        });
                    }
                }
            }

            return reservedPhones;
        }

        // Corrected GetPhoneNumberStatusReport method
        public List<PhoneNumberStatusReport> GetPhoneNumberStatusReport(int? deviceId = null, string status = null)
        {
            var list = new List<PhoneNumberStatusReport>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = @"
WITH PhoneStatus AS (
    SELECT 
        p.Id AS PhoneNumberId,
        d.Id AS DeviceId,
        d.Name AS Device,
        CASE 
            WHEN EXISTS (
                SELECT 1 FROM PhoneNumberReservation r 
                WHERE r.PhoneNumberId = p.Id AND r.EED IS NULL
            ) THEN 'Reserved'
            ELSE 'Unreserved'
        END AS PhoneNumberStatus
    FROM PhoneNumber p
    JOIN Device d ON p.DeviceId = d.Id
)
SELECT
    Device,
    PhoneNumberStatus,
    COUNT(*) AS NumberOfPhoneNumbers
FROM PhoneStatus
WHERE (@DeviceId IS NULL OR DeviceId = @DeviceId)
GROUP BY Device, PhoneNumberStatus
ORDER BY Device, PhoneNumberStatus;
";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@DeviceId", (object)deviceId ?? DBNull.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string rowStatus = reader.GetString(1);

                            if (string.IsNullOrEmpty(status) || status == rowStatus)
                            {
                                list.Add(new PhoneNumberStatusReport
                                {
                                    Device = reader.GetString(0),
                                    PhoneNumberStatus = rowStatus,
                                    NumberOfPhoneNumbers = reader.GetInt32(2)
                                });
                            }
                        }
                    }
                }
            }

            return list;
        }


    }
}
