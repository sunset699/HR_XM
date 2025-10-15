using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface ICFSKService
    {
        Task<List<CFSK>> GetAllSecondKind();

        Task<int> AddSecondKind(CFSK c);

        Task<int> UpdateSecondKind(CFSK c);

        Task<int> DeleteSecondKind(int cskId);
    }
}
