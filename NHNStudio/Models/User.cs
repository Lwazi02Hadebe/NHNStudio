using System;

namespace NHNStudio.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class ClientProfile
    {
        public int ProfileID { get; set; }
        public int UserID { get; set; }
        public string Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Preferences { get; set; }
    }
}
