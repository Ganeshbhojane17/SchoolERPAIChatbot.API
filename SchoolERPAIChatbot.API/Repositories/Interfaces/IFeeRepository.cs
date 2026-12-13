using SchoolERPAIChatbot.API.Models.Fees;

namespace SchoolERPAIChatbot.API.Repositories.Interfaces
{
    public interface IFeeRepository
    {
        Task<StudentFeeSummary?> GetStudentFeeDetailsAsync(int studentId,
            string academicYear, CancellationToken cancellationToken);
    }
}
