using System.Data;
using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace HR.Controllers
{
    public class CFFKController : Controller
    {
        private readonly ICFFKService _cffkService;

        public CFFKController(ICFFKService cffkService)
        {
            _cffkService = cffkService;
        }

        // 返回页面视图
        public IActionResult Index()
        {
            return View();
        }

        // 获取所有I级机构数据
        [HttpGet]
        public async Task<IActionResult> GetAllCFFK()
        {
            try
            {
                var result = await _cffkService.GetAllCFFK();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "获取数据失败: " + ex.Message });
            }
        }

        // 新增I级机构
        [HttpPost]
        public async Task<IActionResult> AddCFFK([FromBody] CFFK model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.FirstKindId) || string.IsNullOrWhiteSpace(model.FirstKindName))
                {
                    return Json(new { success = false, message = "机构编码和机构名称不能为空" });
                }

                var result = await _cffkService.AddCFFK(model);
                if (result > 0)
                {
                    return Json(new { success = true, message = "新增成功" });
                }
                else
                {
                    return Json(new { success = false, message = "新增失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "新增失败: " + ex.Message });
            }
        }

        // 更新I级机构
        [HttpPost]
        public async Task<IActionResult> UpdateCFFK([FromBody] CFFK model)
        {
            try
            {
                if (model.FfkId <= 0 || string.IsNullOrWhiteSpace(model.FirstKindId) || string.IsNullOrWhiteSpace(model.FirstKindName))
                {
                    return Json(new { success = false, message = "参数不完整" });
                }

                var result = await _cffkService.UpdateCFFK(model);
                if (result > 0)
                {
                    return Json(new { success = true, message = "更新成功" });
                }
                else
                {
                    return Json(new { success = false, message = "更新失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "更新失败: " + ex.Message });
            }
        }

        // 删除I级机构
        [HttpPost]
        public async Task<IActionResult> DeleteCFFK([FromBody] DeleteRequest request)
        {
            try
            {
                if (request.FfkId <= 0)
                {
                    return Json(new { success = false, message = "参数无效" });
                }

                var result = await _cffkService.DeleteCFFK(request.FfkId);
                if (result > 0)
                {
                    return Json(new { success = true, message = "删除成功" });
                }
                else
                {
                    return Json(new { success = false, message = "删除失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "删除失败: " + ex.Message });
            }
        }
    }

    // 删除请求模型
    public class DeleteRequest
    {
        public int FfkId { get; set; }
    }
}