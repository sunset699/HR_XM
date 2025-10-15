using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface ICFFKService
    {
        public Task<int> AddCFFK(CFFK c);
        public Task<int> UpdateCFFK(CFFK c);
        public Task<int> DeleteCFFK(int ffkId);
        public Task<List<CFFK>> GetAllCFFK();
    }
}
