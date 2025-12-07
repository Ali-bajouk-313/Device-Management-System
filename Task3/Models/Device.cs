using System;
using Task3.Models;

namespace Task3.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public enum ClientType
    {
        Individual = 0,
        Organization = 1
    }

    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ClientType Type { get; set; }
        public DateTime? BirthDate { get; set; } 

    public class Phone
    {
        public int Id { get; set; }
        public string Number { get; set; }

        public int ClientId { get; set; }       // ✅ Missing: add this line
        public Device Device { get; set; }      // optional reference
        public int DeviceId { get; set; }       // FK
    }
}

public class PhoneNumberReservation
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; }  // navigation property

    public int PhoneId { get; set; }    // FK to Phone
    public Phone Phone { get; set; }    // navigation property

    public DateTime BED { get; set; }   // Begin Effective Date
    public DateTime? EED { get; set; }  // End Effective Date, nullable
}
