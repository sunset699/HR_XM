using Model;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace IServices
{
    public interface IMCServices
    {
        Task<(bool success, string message)> AddMCAsync(MC mc);
        Task<List<MC>> GetPendingMCsAsync();
        Task<MC> GetMCByIdAsync(int mchId);
        Task<(bool success, string message)> ReviewMCAsync(int mchId, string checker, string checkReason, short checkStatus);
        Task<List<MC>> SearchMCsAsync(JsonElement searchModel);
    }
}
