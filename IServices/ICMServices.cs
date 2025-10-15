using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface ICMServices
    {
        //查询
        Task<List<CM>> GetCMsAsync();
        //删除
        Task<bool> DeleteCMAsync(int makId);
        //添加
        Task<List<CM>> AddCMAsync(string majorKindId, string majorKindName);
        //职位设置添加
        Task<List<CM>> AddCMAsyncTwo(string majorKindId, string majorKindName,string majorId,string majorName);
    }
}
