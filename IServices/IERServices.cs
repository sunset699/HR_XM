using Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IServices
{
    public interface IERServices
    {
        Task<List<ER>> GetERAsync();
        Task<List<ER>> GetERAsyncTWO();
        Task<List<ER>> GetERAsyncTHREE();

        Task<ER_EICombined> GetCombinedDataByResIdAsync(int resId);

        Task<bool> UpdatePassCheckCommentAsync(int resId, string passCheckComment, int checkStatus);
        Task<bool> UpdatePassPassCommentAsync(int resId, string passPassComment, int checkStatus);

        Task<ER> GetERByResIdAsync(int resId);
        Task<EI> GetEIByHumanNameAsync(string humanName);
    }
    public class ER_EICombined : ER
    {
        // EI 表中的字段
        public int EinId { get; set; }
        public int InterviewAmount { get; set; }
        public string ImageDegree { get; set; }
        public string NativeLanguageDegree { get; set; }
        public string ForeignLanguageDegree { get; set; }
        public string ResponseSpeedDegree { get; set; }
        public string EQDegree { get; set; }
        public string IQDegree { get; set; }
        public string MultiQualityDegree { get; set; }
        public string Result { get; set; }
        public string InterviewComment { get; set; }
        public string CheckComment { get; set; }
    }
}
