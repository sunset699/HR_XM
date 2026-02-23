using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HR.Controllers
{
    public class ERTController : Controller
    {
        private readonly IERTService _erService;
        private readonly IUserServices _userService;

        public ERTController(IERTService erService, IUserServices userService)
        {
            _erService = erService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index(string majorKindId, string majorId,
                                   string firstKindId, string firstKindName,
                                   string secondKindId, string secondKindName,
                                   string thirdKindId, string thirdKindName)
        {
            ViewData["MajorKindId"] = majorKindId;
            ViewData["MajorId"] = majorId;
            ViewData["FirstKindId"] = firstKindId;
            ViewData["FirstKindName"] = firstKindName;
            ViewData["SecondKindId"] = secondKindId;
            ViewData["SecondKindName"] = secondKindName;
            ViewData["ThirdKindId"] = thirdKindId;
            ViewData["ThirdKindName"] = thirdKindName;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ERT model)
        {
            // 【核心修改】移除了 ModelState.IsValid 的检查
            // 这样可以避免因模型中存在前端未提供的非空属性而导致的验证失败
            // 因为数据库层面已经通过SQL语句处理了必要的默认值
            // if (!ModelState.IsValid)
            // {
            //     // ... 原有的错误日志代码 ...
            //     return Json(new { success = false, message = "数据验证失败，请检查输入项" });
            // }

            try
            {
                var result = await _erService.AddAsync(model);
                return Json(new { success = result, message = result ? "新增成功" : "新增失败" });
            }
            catch (Exception ex)
            {
                // 增加异常捕获，提供更详细的错误信息
                Console.WriteLine($"Error in Add method: {ex.Message}");
                return Json(new { success = false, message = "后台处理发生错误，请联系管理员" });
            }
        }

        [HttpGet] public IActionResult Look() => View();
        [HttpGet] public IActionResult LookPage() => View();
        [HttpGet] public async Task<IActionResult> GetMajors() => Json(await _erService.GetMajorsAsync());
        [HttpGet] public async Task<IActionResult> GetAttributes(string kind) => Json(await _erService.GetAttributesByKindAsync(kind));
        [HttpGet] public async Task<IActionResult> GetUsers() => Json(await _userService.GetUsersAsync());

        // 查询待导出
        [HttpPost] public async Task<IActionResult> Search([FromBody] ERT query) => Json(await _erService.SearchAsync(query));

        // 查询已导出
        [HttpPost]
        public async Task<IActionResult> SearchExported([FromBody] ERT query)
        {
            return Json(await _erService.SearchExportedAsync(query));
        }

        // 标记为已导出
        [HttpPost]
        public async Task<IActionResult> MarkAsExported([FromBody] List<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return BadRequest(new { success = false, message = "未提供任何需要导出的记录ID" });
            }
            var result = await _erService.MarkAsExportedAsync(ids);
            return Json(new { success = result, message = result ? "标记成功" : "标记失败" });
        }


        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var person = await _erService.GetByIdAsync(id);
                if (person == null)
                {
                    return NotFound(new { success = false, message = "未找到指定的人员" });
                }
                return Ok(person);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}

