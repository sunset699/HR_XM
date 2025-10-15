using Model;

namespace IServices
{
    public interface ICFTKService
    {
        Task<List<CFTK>> GetAllCFTK();

        Task<List<Level1Option>> GetLevel1Options();

        Task<List<Level2Option>> GetLevel2Options(string firstKindId = "");

        Task<int> AddCFTK(CFTK c);

        Task<int> UpdateCFTK(CFTK c);

        Task<int> DeleteCFTK(int ftkId);
        Task<string> GetFirstKindNameById(string firstKindId);
        Task<string> GetSecondKindNameById(string secondKindId);
    }
}