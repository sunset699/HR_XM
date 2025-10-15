using Model;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace IServices
{
    public interface IHFService
    {
        Task<IEnumerable<HF>> GetAllHF();
        Task<int> AddHF(HF hf);
        Task<string> GetNextHumanIdAsync();
        Task<IEnumerable<HF>> GetUncheckedHFAsync(JsonElement searchModel);
        Task<HF> GetHFByIdAsync(int hufId);
        Task<int> UpdateReviewAsync(HF hf);
        Task<IEnumerable<HF>> SearchHFAsync(JsonElement searchModel);
        Task<int> UpdateHFAsync(HF hf);
        Task<IEnumerable<HF>> SearchDeletedHFAsync(JsonElement searchModel);
        Task<IEnumerable<HF>> GetAllDeletedHFAsync();
        Task<int> SoftDeleteHFAsync(int hufId);
        Task<int> RecoverHFAsync(int hufId);
        Task<int> DestroyHFAsync(int hufId);
    }
}

