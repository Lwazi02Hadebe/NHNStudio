using System;

namespace NHNStudio.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int BookingID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TransactionID { get; set; }
        public string CardLastFour { get; set; }
        public string Status { get; set; }
    }

    public class Receipt
    {
        public int ReceiptID { get; set; }
        public int PaymentID { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime GeneratedDate { get; set; }
        public string PDFPath { get; set; }
    }
}
