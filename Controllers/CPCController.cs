using Microsoft.AspNetCore.Mvc;
using IServices;
using Model;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    public class CPCController : Controller
    {
        private readonly ICPCService _service;

        public CPCController(ICPCService service)
        {
            _service = service;
        }


        public IActionResult Index()
        {
            return View(); // 返回一个只包含 Vue 挂载点的空页面
        }
        // 主界面
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            var list = await _service.GetCPCs();
            return Ok(list); // 返回 JSON
        }

        [HttpPost]
        public async Task<IActionResult> CreateCPC([FromBody] CPC c)
        {
            if (ModelState.IsValid)
            {
                await _service.Add(c);
                return Ok(new { success = true, message = "新增成功" });
            }
            return BadRequest(new { success = false, message = "参数错误" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCPC([FromBody] int PbcId)
        {
            if (PbcId > 0)
            {
                await _service.Delete(PbcId);
                return Ok(new { success = true, message = "删除成功" });
            }
            return BadRequest(new { success = false, message = "无效的ID" });
        }

    }
}