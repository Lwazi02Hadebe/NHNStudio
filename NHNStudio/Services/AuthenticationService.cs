using System;
using System.Data.SqlClient;
using NHNStudio.Models;

namespace NHNStudio.Services
{
    public class AuthenticationService
    {
        private readonly DatabaseService databaseService;

        public AuthenticationService()
        {
            databaseService = new DatabaseService();
        }

        public User Authenticate(string username, string password)
        {
            // SIMPLE VERSION - Direct password comparison
            string query = @"SELECT u.*, cp.ProfileID, cp.Address, cp.DateOfBirth, cp.Preferences 
                           FROM Users u 
                           LEFT JOIN ClientProfiles cp ON u.UserID = cp.UserID 
                           WHERE u.Username = @Username AND u.PasswordHash = @Password AND u.IsActive = 1";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            };

            var dataTable = databaseService.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count == 0)
                return null;

            var row = dataTable.Rows[0];

            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                Email = row["Email"].ToString(),
                FullName = row["FullName"].ToString(),
                Phone = row["Phone"]?.ToString(),
                Role = row["Role"].ToString(),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            // Simple password change
            string query = "UPDATE Users SET PasswordHash = @NewPassword WHERE UserID = @UserID AND PasswordHash = @OldPassword";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@NewPassword", newPassword),
                new SqlParameter("@UserID", userId),
                new SqlParameter("@OldPassword", oldPassword)
            };

            return databaseService.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool RegisterClient(User user, string password)
        {
            string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username OR Email = @Email";
            var checkParams = new SqlParameter[]
            {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@Email", user.Email)
            };

            int exists = Convert.ToInt32(databaseService.ExecuteScalar(checkQuery, checkParams));
            if (exists > 0) return false;

            string query = @"INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone, Role) 
                           VALUES (@Username, @Password, @Email, @FullName, @Phone, 'Client');
                           SELECT SCOPE_IDENTITY();";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@Password", password),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Phone", user.Phone ?? (object)DBNull.Value)
            };

            var userId = databaseService.ExecuteScalar(query, parameters);

            if (userId != null)
            {
                string profileQuery = "INSERT INTO ClientProfiles (UserID) VALUES (@UserID)";
                databaseService.ExecuteNonQuery(profileQuery,
                    new SqlParameter[] { new SqlParameter("@UserID", userId) });

                LogAudit(Convert.ToInt32(userId), "User Registration", "New client registered");
                return true;
            }

            return false;
        }

        private void LogAudit(int userId, string action, string details)
        {
            string query = "INSERT INTO AuditLogs (UserID, Action, Details) VALUES (@UserID, @Action, @Details)";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Action", action),
                new SqlParameter("@Details", details)
            };
            databaseService.ExecuteNonQuery(query, parameters);
        }
    }
}