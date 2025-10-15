using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IServices
{
    public class GrantSummary
    {
        public string SalaryGrantId { get; set; }
        public string FirstKindName { get; set; }
        public string SecondKindName { get; set; }
        public string ThirdKindName { get; set; }
        public int HumanAmount { get; set; }
        public decimal SalaryStandardSum { get; set; }
        public decimal SalaryPaidSum { get; set; }
        public string Register { get; set; }
        public DateTime? RegistTime { get; set; }
        public string Checker { get; set; }
        public int CheckStatus { get; set; }
        public DateTime? CheckTime { get; set; }
    }

    public class HumanFileUpdateDetail
    {
        public string HumanId { get; set; }
        public decimal BounsSum { get; set; } // Corresponds to BonusAmount in DB
        public decimal SaleSum { get; set; } // Note: No column in HF table
        public decimal DeductSum { get; set; } // Note: No column in HF table
        public decimal SalaryPaidSum { get; set; }
    }
    public interface ISGService
    {
        Task<IEnumerable<GrantSummary>> GetPendingRegistrationHumanFilesAsync(int grantType);

        Task<IEnumerable<GrantSummary>> GetPendingReviewHumanFilesAsync();

        Task<IEnumerable<GrantSummary>> SearchGrantsAsync(string grantId, string keyword, DateTime? startDate, DateTime? endDate);

        Task<IEnumerable<object>> GetHumanFilesByGrantIdAsync(string grantId, int? checkStatus);

        Task<(bool success, string message)> UpdateHumanFileSalaryDetailsAsync(string grantId, List<HumanFileUpdateDetail> details);

        Task<(bool success, string message)> SubmitRegistrationAsync(string grantId, string registerName);

        Task<(bool success, string message)> SubmitReviewAsync(string grantId, bool isApproved, string checker);

        Task<(string StandardName, List<SSD> Details)> GetSalaryDetailsByGrantAndHumanIdAsync(string salaryGrantId, string humanId);
    }
}

