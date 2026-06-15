using System;
using System.Text.RegularExpressions;

namespace NHNStudio.Utils
{
    public static class Validators
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Phone is optional

            return Regex.IsMatch(phone, @"^\+?[\d\s\-\(\)]{7,15}$");
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            // At least 6 characters
            return password.Length >= 6;
        }

        public static bool IsValidCardNumber(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return false;

            // Remove spaces and dashes
            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            // Check if it's all digits and correct length
            if (!Regex.IsMatch(cardNumber, @"^\d{13,19}$"))
                return false;

            // Luhn algorithm check
            int sum = 0;
            bool alternate = false;
            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                int n = int.Parse(cardNumber[i].ToString());
                if (alternate)
                {
                    n *= 2;
                    if (n > 9)
                        n -= 9;
                }
                sum += n;
                alternate = !alternate;
            }

            return (sum % 10 == 0);
        }

        public static bool IsValidExpiryDate(string expiry)
        {
            if (string.IsNullOrWhiteSpace(expiry))
                return false;

            if (!Regex.IsMatch(expiry, @"^(0[1-9]|1[0-2])\/([0-9]{2})$"))
                return false;

            var parts = expiry.Split('/');
            int month = int.Parse(parts[0]);
            int year = int.Parse(parts[1]) + 2000; // Convert to 4-digit year

            var expiryDate = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
            return expiryDate >= DateTime.Now;
        }

        public static bool IsValidCVV(string cvv)
        {
            if (string.IsNullOrWhiteSpace(cvv))
                return false;

            return Regex.IsMatch(cvv, @"^\d{3,4}$");
        }

        public static string MaskCardNumber(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 4)
                return cardNumber;

            string lastFour = cardNumber.Substring(cardNumber.Length - 4);
            return $"**** **** **** {lastFour}";
        }

        public static bool IsFutureDate(DateTime date)
        {
            return date.Date > DateTime.Now.Date;
        }

        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]{3,20}$");
        }
    }
}
