using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Task3.Models
{
    public class ClientTypeReport
    {
        public string Type { get; set; }         // e.g., "Individual", "Organization"
        public int NoOfClients { get; set; }     // e.g., 5, 12, etc.
    }
}
