using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface ISSDService
    {
        Task<List<SSD>> GetSSDs();

        Task<SSD> GetById(int id);
        Task<int>  Add(SSD s);

        Task<int> Delete(int id);

        Task<int> Update(SSD s );

        Task<List<SSD>> GetRewards();                     // 列表
        Task<SSD> GetRewardById(int id);                 // 单条查询
        Task<int> AddReward(string humanName);           // 新增
        Task<int> UpdateReward(int id, string humanName); // 修改
    }
}
