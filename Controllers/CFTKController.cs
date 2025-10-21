using System.Data;
using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace HR.Controllers
{
    public class CFTKController : Controller
    {
        private readonly ICFTKService _cftkService;

        public CFTKController(ICFTKService cftkService)
        {
            _cftkService = cftkService;
        }

        // 返回页面视图
        public IActionResult Index()
        {
            return View();
        }

        // 获取所有III级机构数据
        [HttpGet]
        public async Task<IActionResult> GetAllCFTK()
        {
            try
            {
                var result = await _cftkService.GetAllCFTK();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "获取数据失败: " + ex.Message });
            }
        }

        // 获取I级机构选项（从CFFK表）
        [HttpGet]
        public async Task<IActionResult> GetLevel1Options()
        {
            try
            {
                var result = await _cftkService.GetLevel1Options();
                // 添加调试信息
                Console.WriteLine($"获取到 {result.Count} 个I级机构选项");
                return Json(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取I级机构选项失败: {ex.Message}");
                return Json(new List<Level1Option>());
            }
        }

        // 获取II级机构选项（从CFSK表）
        [HttpGet]
        public async Task<IActionResult> GetLevel2Options(string firstKindId = "")
        {
            try
            {
                Console.WriteLine($"请求II级机构选项，FirstKindId: '{firstKindId}'");
                var result = await _cftkService.GetLevel2Options(firstKindId);
                Console.WriteLine($"获取到 {result.Count} 个II级机构选项");

                // 返回数据，确保字段名称正确
                return Json(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取II级机构选项失败: {ex.Message}");
                return Json(new List<Level2Option>());
            }
        }

        // 新增III级机构
        [HttpPost]
        public async Task<IActionResult> AddCFTK([FromBody] CFTK model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.FirstKindId) ||
                    string.IsNullOrWhiteSpace(model.SecondKindId) ||
                    string.IsNullOrWhiteSpace(model.ThirdKindId) ||
                    string.IsNullOrWhiteSpace(model.ThirdKindName))
                {
                    return Json(new { success = false, message = "I级机构、II级机构、III级机构编号和名称不能为空" });
                }

                // 检查III级机构编号是否已存在
                var existing = await _cftkService.GetAllCFTK();
                if (existing.Any(x => x.ThirdKindId == model.ThirdKindId))
                {
                    return Json(new { success = false, message = "III级机构编号已存在" });
                }

                // 确保机构名称被正确设置
                if (string.IsNullOrWhiteSpace(model.FirstKindName))
                {
                    model.FirstKindName = await _cftkService.GetFirstKindNameById(model.FirstKindId);
                }
                if (string.IsNullOrWhiteSpace(model.SecondKindName))
                {
                    model.SecondKindName = await _cftkService.GetSecondKindNameById(model.SecondKindId);
                }

                var result = await _cftkService.AddCFTK(model);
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
                Console.WriteLine($"新增III级机构失败: {ex.Message}");
                return Json(new { success = false, message = "新增失败: " + ex.Message });
            }
        }

        // 更新III级机构
        [HttpPost]
        public async Task<IActionResult> UpdateCFTK([FromBody] CFTK model)
        {
            try
            {
                if (model.FtkId <= 0 ||
                    string.IsNullOrWhiteSpace(model.FirstKindId) ||
                    string.IsNullOrWhiteSpace(model.SecondKindId) ||
                    string.IsNullOrWhiteSpace(model.ThirdKindId) ||
                    string.IsNullOrWhiteSpace(model.ThirdKindName))
                {
                    return Json(new { success = false, message = "参数不完整" });
                }

                // 确保机构名称被正确设置
                if (string.IsNullOrWhiteSpace(model.FirstKindName))
                {
                    model.FirstKindName = await _cftkService.GetFirstKindNameById(model.FirstKindId);
                }
                if (string.IsNullOrWhiteSpace(model.SecondKindName))
                {
                    model.SecondKindName = await _cftkService.GetSecondKindNameById(model.SecondKindId);
                }

                var result = await _cftkService.UpdateCFTK(model);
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
                Console.WriteLine($"更新III级机构失败: {ex.Message}");
                return Json(new { success = false, message = "更新失败: " + ex.Message });
            }
        }

        // 删除III级机构
        [HttpPost]
        public async Task<IActionResult> DeleteCFTK([FromBody] DeleteCFTKRequest request)
        {
            try
            {
                if (request.FtkId <= 0)
                {
                    return Json(new { success = false, message = "参数无效" });
                }

                var result = await _cftkService.DeleteCFTK(request.FtkId);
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
                Console.WriteLine($"删除III级机构失败: {ex.Message}");
                return Json(new { success = false, message = "删除失败: " + ex.Message });
            }
        }
    }

    // 删除请求模型
    public class DeleteCFTKRequest
    {
        public int FtkId { get; set; }
    }
}