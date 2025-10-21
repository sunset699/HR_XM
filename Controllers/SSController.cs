using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HR.Controllers
{
    public class SSController : Controller
    {
        private readonly ISSService _ssService;

        public SSController(ISSService ssService)
        {
            _ssService = ssService;
        }

        // --- 视图页面 ---
        public IActionResult Index() => View();
        public IActionResult Add() => View();
        public IActionResult Review() => View();
        public IActionResult Select() => View();
        public IActionResult Update() => View();

        public async Task<IActionResult> Change(int ssdId)
        {
            try
            {
                var model = await _ssService.GetSSByIdAsync(ssdId);
                if (model == null)
                {
                    return NotFound("薪酬标准不存在");
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
            }
        }

        // --- API 接口 ---

        [HttpGet]
        public async Task<IActionResult> SearchSS(string standardId = null, string keyword = null, string startDate = null, string endDate = null, bool onlyChangeable = false, bool onlyUnreviewed = false, int page = 1, int pageSize = 10)
        {
            try
            {
                DateTime? parsedStartDate = null;
                if (!string.IsNullOrWhiteSpace(startDate) && DateTime.TryParse(startDate, out DateTime tempStartDate))
                {
                    parsedStartDate = tempStartDate;
                }

                DateTime? parsedEndDate = null;
                if (!string.IsNullOrWhiteSpace(endDate) && DateTime.TryParse(endDate, out DateTime tempEndDate))
                {
                    parsedEndDate = tempEndDate.Date.AddDays(1).AddSeconds(-1);
                }

                var (list, totalCount) = await _ssService.SearchSSAsync(standardId, keyword, parsedStartDate, parsedEndDate, onlyChangeable, onlyUnreviewed, page, pageSize);

                return Json(new
                {
                    success = true,
                    data = list.Select(ss => new
                    {
                        ss.SsdId,
                        ss.StandardId,
                        ss.StandardName,
                        ss.Designer,
                        ss.Register,
                        ss.Checker,
                        ss.Changer,
                        RegistTime = ss.RegistTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                        CheckTime = ss.CheckTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                        ChangeTime = ss.ChangeTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                        ss.SalarySum,
                        ss.CheckStatus,
                        ss.ChangeStatus,
                        ss.CheckComment,
                        ss.Remark
                    }).ToList(),
                    total = totalCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSSById(int ssdId)
        {
            try
            {
                var result = await _ssService.GetSSByIdAsync(ssdId);
                if (result == null)
                {
                    return Json(new { success = false, message = "薪酬标准不存在" });
                }
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddSS([FromBody] SS model)
        {
            try
            {
                var result = await _ssService.AddSSAsync(model);
                return Json(new { success = result.success, message = result.message, ssdId = result.ssdId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"添加失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSS([FromBody] SS model)
        {
            try
            {
                var result = await _ssService.UpdateSSAsync(model);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangeSS([FromBody] SS model)
        {
            try
            {
                var result = await _ssService.ChangeSSAsync(model);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveSS([FromBody] ApproveRequest request)
        {
            try
            {
                var result = await _ssService.ApproveSSAsync(request.SsdId, request.Checker, request.CheckComment, request.CheckStatus);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSS([FromBody] SS request)
        {
            try
            {
                var result = await _ssService.DeleteSSAsync(request.SsdId);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GenerateStandardId()
        {
            try
            {
                var standardId = await _ssService.GenerateStandardIdAsync();
                return Json(new { success = true, standardId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStandardNames()
        {
            try
            {
                var standardNames = await _ssService.GetAllStandardNamesAsync();
                return Json(new { success = true, standardNames });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetItemsByStandardName(string standardName)
        {
            try
            {
                var items = await _ssService.GetItemsByStandardNameAsync(standardName);
                return Json(new { success = true, items });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult CalculateSalarySum([FromBody] List<SSD> details)
        {
            try
            {
                var sum = _ssService.CalculateSalarySum(details);
                return Json(new { success = true, sum });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class ApproveRequest
    {
        public int SsdId { get; set; }
        public string Checker { get; set; }
        public string CheckComment { get; set; }
        public int CheckStatus { get; set; }
    }
}

