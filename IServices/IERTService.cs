using Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IServices
{
    public interface IERTService
    {
        // 新增 ER
        Task<bool> AddAsync(ERT model);

        // 获取职位级联数据
        Task<IEnumerable<CM>> GetMajorsAsync();

        // 获取下拉数据
        Task<IEnumerable<CPC>> GetAttributesByKindAsync(string kind);

        // 查询未导出的简历
        Task<IEnumerable<ERT>> SearchAsync(ERT query);

        // 【新增】查询已导出的简历
        Task<IEnumerable<ERT>> SearchExportedAsync(ERT query);

        // 【新增】标记为已导出
        Task<bool> MarkAsExportedAsync(List<int> ids);

        // 根据ID获取简历详情
        Task<ERT> GetByIdAsync(int resId);
    }
}
