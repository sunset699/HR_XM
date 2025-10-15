using Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IServices
{
    public interface IEIService
    {
        Task<IEnumerable<ER>> GetPendingInterviewResumesAsync();

        Task<ER> GetResumeByIdAsync(int resumeId);

        Task<bool> AddInterviewAsync(EI interview);

        Task<IEnumerable<InterviewViewModel>> GetPendingScreeningInterviewsAsync();

        Task<InterviewViewModel> GetInterviewDetailsByIdAsync(int interviewId);

        Task<bool> UpdateScreeningResultAsync(int interviewId, string result, string checker, string comment);
    }
}

