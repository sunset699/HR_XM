using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace HR.Controllers
{
    public class CFSKController : Controller
    {
        private readonly ICFSKService _cFSKService;
        public CFSKController(ICFSKService cFSKService)
        {
            _cFSKService = cFSKService;
        }
        public IActionResult Index()
        {
            return View();
        }
        // 获取所有II级机构数据
        [HttpGet]
        public async Task<IActionResult> GetAllSecondKind()
        {
            try
            {
                var result = await _cFSKService.GetAllSecondKind();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "获取数据失败: " + ex.Message });
            }
        }

        // 新增II级机构
        [HttpPost]
        public async Task<IActionResult> AddSecondKind([FromBody] CFSK model)
        {
            try
            {
                if (model.FirstKindId <= 0 || string.IsNullOrWhiteSpace(model.SecondKindId) || string.IsNullOrWhiteSpace(model.SecondKindName))
                {
                    return Json(new { success = false, message = "I级机构、II级机构编号和机构名称不能为空" });
                }

                var result = await _cFSKService.AddSecondKind(model);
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

        // 更新II级机构
        [HttpPost]
        public async Task<IActionResult> UpdateSecondKind([FromBody] CFSK model)
        {
            try
            {
                if (model.FskId <= 0 || model.FirstKindId <= 0 || string.IsNullOrWhiteSpace(model.SecondKindId) || string.IsNullOrWhiteSpace(model.SecondKindName))
                {
                    return Json(new { success = false, message = "参数不完整" });
                }

                var result = await _cFSKService.UpdateSecondKind(model);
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

        // 删除II级机构
        [HttpPost]
        public async Task<IActionResult> DeleteSecondKind([FromBody] DeleteSecondKindRequest request)
        {
            try
            {
                if (request.FskId <= 0)
                {
                    return Json(new { success = false, message = "参数无效" });
                }

                var result = await _cFSKService.DeleteSecondKind(request.FskId);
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

    public class DeleteSecondKindRequest
    {
        public int FskId { get; set; }
    }
}
