using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Task3.Models
{
    public class PhoneNumberStatusReport
    {
        public string Device { get; set; }
        public string PhoneNumberStatus { get; set; } // "Reserved" or "Unreserved"
        public int NumberOfPhoneNumbers { get; set; }
    }
}
