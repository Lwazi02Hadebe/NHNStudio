using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Configuration;
using System.Drawing.Printing;
using System.IO;
using System.Xml.Linq;

namespace NHNStudio.Services
{
    public class PDFService
    {
        private readonly string receiptPath;
        private readonly string reportPath;
        private readonly PaymentService paymentService;

        public PDFService()
        {
            receiptPath = ConfigurationManager.AppSettings["ReceiptPath"];
            reportPath = ConfigurationManager.AppSettings["ReportPath"];
            paymentService = new PaymentService();

            Directory.CreateDirectory(receiptPath);
            Directory.CreateDirectory(reportPath);
        }

        public string GenerateReceiptPDF(int paymentId)
        {
            var (payment, booking, user) = paymentService.GetReceiptDetails(paymentId);

            if (payment == null) return null;

            string fileName = $"Receipt_{payment.TransactionID}.pdf";
            string filePath = Path.Combine(receiptPath, fileName);

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                Document document = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter writer = PdfWriter.GetInstance(document, fs);
                document.Open();

                // Add company header
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                document.Add(new Paragraph("NHN Studio", titleFont));
                document.Add(new Paragraph("Photography Services", normalFont));
                document.Add(new Paragraph("123 Photography Lane, Studio City", normalFont));
                document.Add(new Paragraph("Phone: +1-234-567-8900", normalFont));
                document.Add(new Paragraph(" "));

                // Receipt title
                document.Add(new Paragraph("PAYMENT RECEIPT", headerFont));
                document.Add(new Paragraph($"Receipt #: {payment.TransactionID}", normalFont));
                document.Add(new Paragraph($"Date: {payment.PaymentDate:MMMM dd, yyyy HH:mm}", normalFont));
                document.Add(new Paragraph(" "));

                // Client information
                document.Add(new Paragraph("CLIENT INFORMATION", headerFont));
                document.Add(new Paragraph($"Name: {user.FullName}", normalFont));
                document.Add(new Paragraph($"Email: {user.Email}", normalFont));
                if (!string.IsNullOrEmpty(user.Phone))
                    document.Add(new Paragraph($"Phone: {user.Phone}", normalFont));
                document.Add(new Paragraph(" "));

                // Booking details
                document.Add(new Paragraph("BOOKING DETAILS", headerFont));
                document.Add(new Paragraph($"Package: {booking.PackageName}", normalFont));
                document.Add(new Paragraph($"Shoot Type: {booking.ShootType}", normalFont));
                document.Add(new Paragraph($"Shoot Date: {booking.ShootDate:MMMM dd, yyyy}", normalFont));
                if (!string.IsNullOrEmpty(booking.Location))
                    document.Add(new Paragraph($"Location: {booking.Location}", normalFont));
                document.Add(new Paragraph(" "));

                // Payment details
                document.Add(new Paragraph("PAYMENT DETAILS", headerFont));
                document.Add(new Paragraph($"Payment Method: {payment.PaymentMethod}", normalFont));
                if (payment.PaymentMethod == "Visa" && !string.IsNullOrEmpty(payment.CardLastFour))
                    document.Add(new Paragraph($"Card: **** **** **** {payment.CardLastFour}", normalFont));
                document.Add(new Paragraph($"Amount Paid: ${payment.Amount:F2}", normalFont));
                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("Thank you for your business!", headerFont));

                document.Close();
            }

            // Update receipt path in database
            UpdateReceiptPath(paymentId, filePath);
            return filePath;
        }

        private void UpdateReceiptPath(int paymentId, string filePath)
        {
            var dbService = new DatabaseService();
            string query = "UPDATE Receipts SET PDFPath = @PDFPath WHERE PaymentID = @PaymentID";
            var parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@PDFPath", filePath),
                new System.Data.SqlClient.SqlParameter("@PaymentID", paymentId)
            };
            dbService.ExecuteNonQuery(query, parameters);
        }

        public string GenerateFinancialReport(DateTime startDate, DateTime endDate)
        {
            string fileName = $"FinancialReport_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.pdf";
            string filePath = Path.Combine(reportPath, fileName);

            var dbService = new DatabaseService();
            string query = @"SELECT 
                COUNT(DISTINCT b.BookingID) as TotalBookings,
                SUM(p.Amount) as TotalRevenue,
                AVG(p.Amount) as AverageBooking,
                COUNT(CASE WHEN p.PaymentMethod = 'Visa' THEN 1 END) as VisaPayments,
                COUNT(CASE WHEN p.PaymentMethod = 'Cash' THEN 1 END) as CashPayments
            FROM Payments p
            INNER JOIN Bookings b ON p.BookingID = b.BookingID
            WHERE p.PaymentDate BETWEEN @StartDate AND @EndDate
            AND p.Status = 'Completed'";

            var parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@StartDate", startDate),
                new System.Data.SqlClient.SqlParameter("@EndDate", endDate)
            };

            var dataTable = dbService.ExecuteQuery(query, parameters);

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                Document document = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter writer = PdfWriter.GetInstance(document, fs);
                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                document.Add(new Paragraph("NHN Studio - Financial Report", titleFont));
                document.Add(new Paragraph($"Period: {startDate:MMMM dd, yyyy} - {endDate:MMMM dd, yyyy}", normalFont));
                document.Add(new Paragraph($"Generated: {DateTime.Now:MMMM dd, yyyy HH:mm}", normalFont));
                document.Add(new Paragraph(" "));

                if (dataTable.Rows.Count > 0)
                {
                    var row = dataTable.Rows[0];

                    document.Add(new Paragraph("FINANCIAL SUMMARY", headerFont));
                    document.Add(new Paragraph(" "));

                    document.Add(new Paragraph($"Total Bookings: {row["TotalBookings"]}", normalFont));
                    document.Add(new Paragraph($"Total Revenue: ${Convert.ToDecimal(row["TotalRevenue"]):F2}", normalFont));
                    document.Add(new Paragraph($"Average Booking Value: ${Convert.ToDecimal(row["AverageBooking"]):F2}", normalFont));
                    document.Add(new Paragraph($"Visa Payments: {row["VisaPayments"]}", normalFont));
                    document.Add(new Paragraph($"Cash Payments: {row["CashPayments"]}", normalFont));
                }

                document.Close();
            }

            return filePath;
        }
    }
}
