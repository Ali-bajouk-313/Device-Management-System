using System;

namespace Task3.Models
{
    public class PhoneNumberReservation
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }  // Navigation property

        public int PhoneId { get; set; }
        public Phone Phone { get; set; }    // Navigation property

        public DateTime BED { get; set; }   // Begin Effective Date
        public DateTime? EED { get; set; }  // End Effective Date (nullable)
    }
}
