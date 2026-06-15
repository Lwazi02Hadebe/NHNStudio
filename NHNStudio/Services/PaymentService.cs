using System;
using System.Data.SqlClient;
using NHNStudio.Models;

namespace NHNStudio.Services
{
    public class PaymentService
    {
        private readonly DatabaseService databaseService;

        public PaymentService()
        {
            databaseService = new DatabaseService();
        }

        public (int paymentId, string transactionId) ProcessPayment(Payment payment)
        {
            string transactionId = GenerateTransactionId();

            string query = @"INSERT INTO Payments (BookingID, Amount, PaymentMethod, PaymentDate, 
                           TransactionID, CardLastFour, Status) 
                           VALUES (@BookingID, @Amount, @PaymentMethod, @PaymentDate, 
                           @TransactionID, @CardLastFour, @Status);
                           SELECT SCOPE_IDENTITY();";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@BookingID", payment.BookingID),
                new SqlParameter("@Amount", payment.Amount),
                new SqlParameter("@PaymentMethod", payment.PaymentMethod),
                new SqlParameter("@PaymentDate", DateTime.Now),
                new SqlParameter("@TransactionID", transactionId),
                new SqlParameter("@CardLastFour", payment.CardLastFour ?? (object)DBNull.Value),
                new SqlParameter("@Status", "Completed")
            };

            var paymentId = Convert.ToInt32(databaseService.ExecuteScalar(query, parameters));

            if (paymentId > 0)
            {
                // Update booking status to approved
                string updateQuery = "UPDATE Bookings SET Status = 'Approved' WHERE BookingID = @BookingID";
                databaseService.ExecuteNonQuery(updateQuery,
                    new SqlParameter[] { new SqlParameter("@BookingID", payment.BookingID) });

                // Generate receipt
                GenerateReceipt(paymentId);
            }

            return (paymentId, transactionId);
        }

        public Receipt GenerateReceipt(int paymentId)
        {
            string receiptNumber = $"RCP-{DateTime.Now:yyyyMMdd}-{paymentId:D6}";

            string query = @"INSERT INTO Receipts (PaymentID, ReceiptNumber) 
                           VALUES (@PaymentID, @ReceiptNumber);
                           SELECT SCOPE_IDENTITY();";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@PaymentID", paymentId),
                new SqlParameter("@ReceiptNumber", receiptNumber)
            };

            var receiptId = Convert.ToInt32(databaseService.ExecuteScalar(query, parameters));

            return new Receipt
            {
                ReceiptID = receiptId,
                PaymentID = paymentId,
                ReceiptNumber = receiptNumber,
                GeneratedDate = DateTime.Now
            };
        }

        public (Payment payment, Booking booking, User user) GetReceiptDetails(int paymentId)
        {
            string query = @"SELECT p.*, b.*, u.FullName, u.Email, u.Phone,
                           pk.PackageName, pt.TypeName as ShootType
                           FROM Payments p
                           INNER JOIN Bookings b ON p.BookingID = b.BookingID
                           INNER JOIN Users u ON b.UserID = u.UserID
                           INNER JOIN PricePackages pk ON b.PackageID = pk.PackageID
                           INNER JOIN PhotoShootTypes pt ON pk.ShootTypeID = pt.ShootTypeID
                           WHERE p.PaymentID = @PaymentID";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@PaymentID", paymentId)
            };

            var dataTable = databaseService.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];

                var payment = new Payment
                {
                    PaymentID = Convert.ToInt32(row["PaymentID"]),
                    BookingID = Convert.ToInt32(row["BookingID"]),
                    Amount = Convert.ToDecimal(row["Amount"]),
                    PaymentMethod = row["PaymentMethod"].ToString(),
                    PaymentDate = Convert.ToDateTime(row["PaymentDate"]),
                    TransactionID = row["TransactionID"].ToString(),
                    CardLastFour = row["CardLastFour"]?.ToString()
                };

                var booking = new Booking
                {
                    BookingID = Convert.ToInt32(row["BookingID"]),
                    ShootDate = Convert.ToDateTime(row["ShootDate"]),
                    Location = row["Location"]?.ToString(),
                    PackageName = row["PackageName"].ToString(),
                    ShootType = row["ShootType"].ToString()
                };

                var user = new User
                {
                    FullName = row["FullName"].ToString(),
                    Email = row["Email"].ToString(),
                    Phone = row["Phone"]?.ToString()
                };

                return (payment, booking, user);
            }

            return (null, null, null);
        }

        private string GenerateTransactionId()
        {
            return $"TXN-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";
        }
    }
}
