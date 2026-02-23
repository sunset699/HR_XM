using Microsoft.AspNetCore.Mvc;
using IServices;
using Model;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace WebApplication1.Controllers
{
    public class EMRController : Controller
    {
        private readonly IEMRService _service;

        public EMRController(IEMRService service)
        {
            _service = service;
        }

        // --- 视图返回 ---
        public IActionResult Create() => View();
        public IActionResult Index() => View();
        public IActionResult Index1() => View();

        // --- API Endpoints ---

        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            try
            {
                var list = await _service.GetEMRs();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"获取列表时出错: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "无效的ID" });

            var emr = await _service.GetEMRById(id);
            if (emr == null)
                return NotFound(new { success = false, message = "未找到指定的记录" });

            return Ok(emr);
        }

        [HttpGet]
        public async Task<IActionResult> GetFirstKinds() => Ok(await _service.GetAllFirstKinds());

        [HttpGet]
        public async Task<IActionResult> GetSecondKinds(string firstKindId) => Ok(await _service.GetSecondKindsByFirstKindId(firstKindId));

        [HttpGet]
        public async Task<IActionResult> GetThirdKinds(string firstKindId, string secondKindId) => Ok(await _service.GetThirdKindsByFirstKindIdAndSecondKindId(firstKindId, secondKindId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EMR emr)
        {
            if (emr == null)
                return BadRequest(new { success = false, message = "提交的数据不能为空" });

            try
            {
                string currentUser = User?.Identity?.Name ?? "system";
                var result = await _service.AddEMR(emr, currentUser);

                return result switch
                {
                    -2 => Conflict(new { success = false, message = $"职位编号 '{emr.MajorId}' 已存在。" }),
                    > 0 => Ok(new { success = true, message = "新增成功" }),
                    _ => throw new Exception("未能创建记录"),
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"服务器内部错误: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] EMR emr)
        {
            if (emr == null || emr.MreId <= 0)
                return BadRequest(new { success = false, message = "无效的数据" });

            try
            {
                string currentUser = User?.Identity?.Name ?? "system";
                var rows = await _service.UpdateEMR(emr, currentUser);
                return Ok(new { success = rows > 0, message = rows > 0 ? "修改成功" : "修改失败或数据未变更" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"更新失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "无效的 ID" });

            var rows = await _service.DeleteEMR(id);
            return Ok(new { success = rows > 0, message = rows > 0 ? "删除成功" : "删除失败" });
        }
    }
}

