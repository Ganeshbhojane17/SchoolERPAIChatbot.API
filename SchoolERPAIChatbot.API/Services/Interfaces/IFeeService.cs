using SchoolERPAIChatbot.API.Models.Fees;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IFeeService
    {
        Task<StudentFeeSummary?> GetStudentFeeDetailsAsync(
           int studentId, string academicYear, CancellationToken cancellationToken);
    }
}
