
using System.Text.Json;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Tools
{
    public class FeeTools
    {
        private readonly IFeeService _feeService;
        public FeeTools(IFeeService feeService)
        {
            _feeService = feeService;
        }

        public async Task<string> GetStudentFeeDetailsAsync(
            int studentId, string academicYear, CancellationToken cancellationToken)
        {
            var feeDetails = await _feeService.GetStudentFeeDetailsAsync(
                    studentId, academicYear, cancellationToken);

            if (feeDetails == null)
            {
                return JsonSerializer.Serialize(new
                {
                    StudentId = studentId,
                    AcademicYear = academicYear,
                    Message = "No fee records found for this student and academic year."
                });
            }

            return JsonSerializer.Serialize(feeDetails);
        }
    }
}
