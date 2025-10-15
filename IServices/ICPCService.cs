using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IServices
{
    public interface ICPCService
    {
        Task<List<CPC>> GetCPCs();

        Task<CPC> GetCPC(int id);
        Task<int> Add(CPC c);

        Task<int> Update(CPC c);

        Task<int> Delete(int id);
    }
}
