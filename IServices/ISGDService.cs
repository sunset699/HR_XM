using Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IServices
{
    public interface ISGDService
    {
        Task<List<SGD>> GetGrantDetailsByIdAsync(string grantId);
        Task<(bool success, string message)> UpdateGrantDetailsAsync(string grantId, List<SGD> details);
    }
}

