using System;

namespace PhumlaKamnandiHotel.Business
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int BookingID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string TransactionReference { get; set; }

        public Payment()
        {
            PaymentDate = DateTime.Now;
            PaymentMethod = "Credit Card";
            TransactionReference = GenerateTransactionReference();
        }

        public Payment(int bookingId, decimal amount, string cardNumber, string cardHolder)
        {
            BookingID = bookingId;
            Amount = amount;
            CardNumber = MaskCardNumber(cardNumber);
            CardHolderName = cardHolder;
            PaymentDate = DateTime.Now;
            PaymentMethod = "Credit Card";
            TransactionReference = GenerateTransactionReference();
        }

        private string GenerateTransactionReference()
        {
            return $"TXN{DateTime.Now:yyyyMMdd}{new Random().Next(1000, 9999)}";
        }

        private string MaskCardNumber(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
                return cardNumber;

            return $"**** **** **** {cardNumber.Substring(cardNumber.Length - 4)}";
        }

        public override string ToString()
        {
            return $"{TransactionReference} - R{Amount:N2} on {PaymentDate:dd/MM/yyyy}";
        }
    }
}
