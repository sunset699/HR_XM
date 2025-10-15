using Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IServices
{
    public interface ISSService
    {
        Task<(List<SS> Data, int TotalCount)> SearchSSAsync(string standardId = null, string keyword = null, DateTime? startDate = null, DateTime? endDate = null, bool onlyChangeable = false, bool onlyUnreviewed = false, int page = 1, int pageSize = 10);

        Task<SS> GetSSByIdAsync(int ssdId);

        Task<(bool success, string message, int ssdId)> AddSSAsync(SS model);

        Task<(bool success, string message)> UpdateSSAsync(SS model);

        Task<(bool success, string message)> ChangeSSAsync(SS model);

        Task<(bool success, string message)> ApproveSSAsync(int ssdId, string checker, string checkComment, int checkStatus);

        Task<(bool success, string message)> DeleteSSAsync(int ssdId);

        Task<string> GenerateStandardIdAsync();

        Task<List<SSD>> GetSalaryDetailsAsync(int ssdId);

        Task<List<string>> GetAllStandardNamesAsync();

        Task<List<SSD>> GetItemsByStandardNameAsync(string standardName);

        decimal CalculateSalarySum(List<SSD> details);

        (bool isValid, string errorMessage) ValidateSSModel(SS model);
    }
}

