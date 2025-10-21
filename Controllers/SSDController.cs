using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using System.Threading.Tasks;

namespace HR.Controllers
{
    public class SSDController : Controller
    {
        private readonly ISSDService _issdService;

        public SSDController(ISSDService issdService)
        {
            _issdService = issdService;
        }

        // 返回前端 Vue 页面
        public IActionResult Index()
        {
            return View(); // 默认去 Views/SSD/Index.cshtml
        }

        // 获取奖励列表
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _issdService.GetRewards();
            return Json(list);
        }

        // 新增奖励
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SSD model)
        {
            if (string.IsNullOrWhiteSpace(model?.ItemName))
            {
                return BadRequest(new { success = false, message = "奖励名称不能为空" });
            }

            await _issdService.AddReward(model.ItemName);
            return Json(new { success = true, message = "新增成功" });
        }

        // 删除奖励
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var rows = await _issdService.Delete(id);
            if (rows > 0)
                return Json(new { success = true, message = "删除成功" });
            else
                return NotFound(new { success = false, message = "未找到记录" });
        }
    }
}