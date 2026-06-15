using System;

namespace NHNStudio.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int UserID { get; set; }
        public int PackageID { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime ShootDate { get; set; }
        public string Location { get; set; }
        public string SpecialRequests { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public string ClientName { get; set; }
        public string PackageName { get; set; }
        public string ShootType { get; set; }
    }
}
