using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using NHNStudio.Models;

namespace NHNStudio.Services
{
    public class NotificationService
    {
        private readonly DatabaseService databaseService;

        public NotificationService()
        {
            databaseService = new DatabaseService();
        }

        public void SendBookingConfirmation(int bookingId)
        {
            string query = @"SELECT u.Email, u.FullName, b.BookingID, b.ShootDate, 
                           p.PackageName, pt.TypeName
                           FROM Bookings b
                           INNER JOIN Users u ON b.UserID = u.UserID
                           INNER JOIN PricePackages p ON b.PackageID = p.PackageID
                           INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
                           WHERE b.BookingID = @BookingID";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@BookingID", bookingId)
            };

            var dataTable = databaseService.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                string email = row["Email"].ToString();
                string fullName = row["FullName"].ToString();
                string packageName = row["PackageName"].ToString();
                string shootType = row["ShootType"].ToString();
                DateTime shootDate = Convert.ToDateTime(row["ShootDate"]);

                string subject = $"Booking Confirmation - NHN Studio";
                string body = $@"Dear {fullName},

Your booking has been confirmed!

Booking Details:
- Booking ID: {bookingId}
- Package: {packageName}
- Shoot Type: {shootType}
- Shoot Date: {shootDate:MMMM dd, yyyy}

Thank you for choosing NHN Studio!

Best regards,
NHN Studio Team";

                // In a real application, you would send an email here
                // For now, we'll log it
                LogNotification(bookingId, email, subject, body);
            }
        }

        public void SendPaymentConfirmation(int paymentId)
        {
            string query = @"SELECT u.Email, u.FullName, p.Amount, p.PaymentMethod, p.TransactionID
                           FROM Payments p
                           INNER JOIN Bookings b ON p.BookingID = b.BookingID
                           INNER JOIN Users u ON b.UserID = u.UserID
                           WHERE p.PaymentID = @PaymentID";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@PaymentID", paymentId)
            };

            var dataTable = databaseService.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                string email = row["Email"].ToString();
                string fullName = row["FullName"].ToString();
                decimal amount = Convert.ToDecimal(row["Amount"]);
                string paymentMethod = row["PaymentMethod"].ToString();
                string transactionId = row["TransactionID"].ToString();

                string subject = $"Payment Confirmation - NHN Studio";
                string body = $@"Dear {fullName},

Your payment has been processed successfully!

Payment Details:
- Amount: ${amount:F2}
- Payment Method: {paymentMethod}
- Transaction ID: {transactionId}

Thank you for your payment!

Best regards,
NHN Studio Team";

                LogNotification(paymentId, email, subject, body);
            }
        }

        private void LogNotification(int referenceId, string email, string subject, string body)
        {
            string query = @"INSERT INTO NotificationLog (ReferenceID, Email, Subject, Body, SentDate)
                           VALUES (@ReferenceID, @Email, @Subject, @Body, @SentDate)";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ReferenceID", referenceId),
                new SqlParameter("@Email", email),
                new SqlParameter("@Subject", subject),
                new SqlParameter("@Body", body),
                new SqlParameter("@SentDate", DateTime.Now)
            };

            databaseService.ExecuteNonQuery(query, parameters);
        }
    }
}
