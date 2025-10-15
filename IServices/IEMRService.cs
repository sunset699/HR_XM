using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
   
    public interface IEMRService
    {
        Task<List<EMR>> GetEMRs();
        Task<List<CFFK>> GetAllFirstKinds();
        Task<List<CFSK>> GetSecondKindsByFirstKindId(string firstKindId);
        Task<List<CFTK>> GetThirdKindsByFirstKindIdAndSecondKindId(string firstKindId, string secondKindId);
        Task<int> AddEMR(EMR emr, string currentUser);
        Task<int> UpdateEMR(EMR emr, string currentUser);

        Task<EMR> GetEMRById(int id);
        Task<int> DeleteEMR(int id);
    }

}
