namespace SchoolERPAIChatbot.API.Models.Fees
{
    public class FeePayment
    {
        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentReference { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = string.Empty;
    }
}
