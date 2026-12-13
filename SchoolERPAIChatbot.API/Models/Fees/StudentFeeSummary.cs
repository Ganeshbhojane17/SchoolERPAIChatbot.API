namespace SchoolERPAIChatbot.API.Models.Fees
{
    public class StudentFeeSummary
    {
        public int StudentId { get; set; }

        public string AcademicYear { get; set; } = string.Empty;

        public decimal TotalFee { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal OutstandingAmount { get; set; }

        public int SuccessfulPaymentCount { get; set; }

        public int PendingPaymentCount { get; set; }

        public List<FeePayment> Payments { get; set; } = [];
    }
}
