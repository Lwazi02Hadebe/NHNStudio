using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NHNStudio.Services
{
    public class ReportService
    {
        private readonly DatabaseService databaseService;

        public ReportService()
        {
            databaseService = new DatabaseService();
        }

        public DataTable GetBookingSummary(DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT 
                pt.TypeName as ShootType,
                COUNT(b.BookingID) as TotalBookings,
                SUM(b.TotalAmount) as TotalRevenue,
                AVG(b.TotalAmount) as AverageBookingValue,
                COUNT(CASE WHEN b.Status = 'Completed' THEN 1 END) as CompletedBookings,
                COUNT(CASE WHEN b.Status = 'Cancelled' THEN 1 END) as CancelledBookings
            FROM Bookings b
            INNER JOIN PricePackages p ON b.PackageID = p.PackageID
            INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
            WHERE b.BookingDate BETWEEN @StartDate AND @EndDate
            GROUP BY pt.TypeName
            ORDER BY TotalRevenue DESC";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            };

            return databaseService.ExecuteQuery(query, parameters);
        }

        public DataTable GetPaymentSummary(DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT 
                PaymentMethod,
                COUNT(*) as TotalPayments,
                SUM(Amount) as TotalAmount,
                AVG(Amount) as AverageAmount,
                MIN(Amount) as MinAmount,
                MAX(Amount) as MaxAmount
            FROM Payments
            WHERE PaymentDate BETWEEN @StartDate AND @EndDate
            AND Status = 'Completed'
            GROUP BY PaymentMethod";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            };

            return databaseService.ExecuteQuery(query, parameters);
        }

        public DataTable GetClientReport()
        {
            string query = @"SELECT 
                u.FullName,
                u.Email,
                u.Phone,
                COUNT(b.BookingID) as TotalBookings,
                SUM(p.Amount) as TotalSpent,
                MAX(b.BookingDate) as LastBookingDate
            FROM Users u
            LEFT JOIN Bookings b ON u.UserID = b.UserID
            LEFT JOIN Payments p ON b.BookingID = p.BookingID
            WHERE u.Role = 'Client' AND u.IsActive = 1
            GROUP BY u.FullName, u.Email, u.Phone
            ORDER BY TotalSpent DESC";

            return databaseService.ExecuteQuery(query);
        }

        public DataTable GetDailyRevenue(DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT 
                CAST(PaymentDate AS DATE) as Date,
                COUNT(*) as NumberOfPayments,
                SUM(Amount) as DailyRevenue,
                PaymentMethod
            FROM Payments
            WHERE PaymentDate BETWEEN @StartDate AND @EndDate
            AND Status = 'Completed'
            GROUP BY CAST(PaymentDate AS DATE), PaymentMethod
            ORDER BY Date DESC";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            };

            return databaseService.ExecuteQuery(query, parameters);
        }

        public Dictionary<string, decimal> GetFinancialMetrics(DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT 
                COALESCE(SUM(Amount), 0) as TotalRevenue,
                COALESCE(AVG(Amount), 0) as AverageTransaction,
                COUNT(*) as TotalTransactions,
                COUNT(DISTINCT b.UserID) as UniqueClients
            FROM Payments p
            INNER JOIN Bookings b ON p.BookingID = b.BookingID
            WHERE p.PaymentDate BETWEEN @StartDate AND @EndDate
            AND p.Status = 'Completed'";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            };

            var dataTable = databaseService.ExecuteQuery(query, parameters);
            var metrics = new Dictionary<string, decimal>();

            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                metrics["TotalRevenue"] = Convert.ToDecimal(row["TotalRevenue"]);
                metrics["AverageTransaction"] = Convert.ToDecimal(row["AverageTransaction"]);
                metrics["TotalTransactions"] = Convert.ToDecimal(row["TotalTransactions"]);
                metrics["UniqueClients"] = Convert.ToDecimal(row["UniqueClients"]);
            }

            return metrics;
        }
    }
}
