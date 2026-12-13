using SchoolERPAIChatbot.API.Models.Fees;
using SchoolERPAIChatbot.API.Repositories.Interfaces;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Services
{
    public class FeeService : IFeeService
    {
        private readonly IFeeRepository _feeRepository;

        public FeeService(IFeeRepository feeRepository)
        {
            _feeRepository = feeRepository;
        }

        public async Task<StudentFeeSummary?> GetStudentFeeDetailsAsync(
            int studentId, string academicYear, CancellationToken cancellationToken)
        {
            if (studentId <= 0)
            {
                throw new ArgumentException("Invalid student ID.");
            }

            if (string.IsNullOrWhiteSpace(academicYear))
            {
                throw new ArgumentException("Academic year is required.");
            }

            // Expected format: YYYY-YYYY
            if (!System.Text.RegularExpressions.Regex.IsMatch(academicYear,
                    @"^\d{4}-\d{4}$"))
            {
                throw new ArgumentException("Academic year must be in YYYY-YYYY format.");
            }

            return await _feeRepository.GetStudentFeeDetailsAsync(
                studentId, academicYear, cancellationToken);
        }
    }
}