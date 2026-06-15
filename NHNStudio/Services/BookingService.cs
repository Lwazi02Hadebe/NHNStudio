using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NHNStudio.Models;

namespace NHNStudio.Services
{
    public class BookingService
    {
        private readonly DatabaseService databaseService;

        public BookingService()
        {
            databaseService = new DatabaseService();
        }

        public int CreateBooking(Booking booking)
        {
            string query = @"INSERT INTO Bookings (UserID, PackageID, BookingDate, ShootDate, Location, 
                           SpecialRequests, Status, TotalAmount) 
                           VALUES (@UserID, @PackageID, @BookingDate, @ShootDate, @Location, 
                           @SpecialRequests, 'Pending', @TotalAmount);
                           SELECT SCOPE_IDENTITY();";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", booking.UserID),
                new SqlParameter("@PackageID", booking.PackageID),
                new SqlParameter("@BookingDate", DateTime.Now),
                new SqlParameter("@ShootDate", booking.ShootDate),
                new SqlParameter("@Location", booking.Location ?? (object)DBNull.Value),
                new SqlParameter("@SpecialRequests", booking.SpecialRequests ?? (object)DBNull.Value),
                new SqlParameter("@TotalAmount", booking.TotalAmount)
            };

            var result = databaseService.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public List<Booking> GetClientBookings(int userId)
        {
            string query = @"SELECT b.*, p.PackageName, pt.TypeName as ShootType, u.FullName as ClientName
                           FROM Bookings b
                           INNER JOIN PricePackages p ON b.PackageID = p.PackageID
                           INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
                           INNER JOIN Users u ON b.UserID = u.UserID
                           WHERE b.UserID = @UserID
                           ORDER BY b.BookingDate DESC";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", userId)
            };

            var dataTable = databaseService.ExecuteQuery(query, parameters);
            return MapBookingsFromDataTable(dataTable);
        }

        public List<Booking> GetAllBookings()
        {
            string query = @"SELECT b.*, p.PackageName, pt.TypeName as ShootType, u.FullName as ClientName
                           FROM Bookings b
                           INNER JOIN PricePackages p ON b.PackageID = p.PackageID
                           INNER JOIN PhotoShootTypes pt ON p.ShootTypeID = pt.ShootTypeID
                           INNER JOIN Users u ON b.UserID = u.UserID
                           ORDER BY b.BookingDate DESC";

            var dataTable = databaseService.ExecuteQuery(query);
            return MapBookingsFromDataTable(dataTable);
        }

        public bool UpdateBookingStatus(int bookingId, string status)
        {
            string query = "UPDATE Bookings SET Status = @Status WHERE BookingID = @BookingID";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Status", status),
                new SqlParameter("@BookingID", bookingId)
            };

            return databaseService.ExecuteNonQuery(query, parameters) > 0;
        }

        private List<Booking> MapBookingsFromDataTable(DataTable dataTable)
        {
            var bookings = new List<Booking>();
            foreach (DataRow row in dataTable.Rows)
            {
                bookings.Add(new Booking
                {
                    BookingID = Convert.ToInt32(row["BookingID"]),
                    UserID = Convert.ToInt32(row["UserID"]),
                    PackageID = Convert.ToInt32(row["PackageID"]),
                    BookingDate = Convert.ToDateTime(row["BookingDate"]),
                    ShootDate = Convert.ToDateTime(row["ShootDate"]),
                    Location = row["Location"]?.ToString(),
                    SpecialRequests = row["SpecialRequests"]?.ToString(),
                    Status = row["Status"].ToString(),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    ClientName = row["ClientName"].ToString(),
                    PackageName = row["PackageName"].ToString(),
                    ShootType = row["ShootType"].ToString()
                });
            }
            return bookings;
        }
    }
}