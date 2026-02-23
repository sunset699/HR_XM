using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HR.Controllers
{
    public class SGController : Controller
    {
        private readonly ISGService _sgService;
        private readonly ISGDService _sgdService;
        private readonly ISSService _ssService;

        public SGController(ISGService sgService, ISGDService sgdService, ISSService ssService)
        {
            _sgService = sgService;
            _sgdService = sgdService;
            _ssService = ssService;
        }

        // 视图路由
        public IActionResult Register() => View();
        public IActionResult Review() => View();
        public IActionResult Select() => View();


        [HttpGet]
        public async Task<IActionResult> GetPendingRegistration(int grantType)
        {
            try
            {
                if (grantType < 1 || grantType > 3)
                {
                    return Json(new { success = false, message = "无效的发放方式" });
                }
                var data = await _sgService.GetPendingRegistrationHumanFilesAsync(grantType);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryDetailsForEmployee(string salaryGrantId, string humanId)
        {
            try
            {
                if (string.IsNullOrEmpty(salaryGrantId) || string.IsNullOrEmpty(humanId))
                {
                    return Json(new { success = false, message = "薪酬单ID和员工ID不能为空" });
                }
                var result = await _sgService.GetSalaryDetailsByGrantAndHumanIdAsync(salaryGrantId, humanId);

                return Json(new { success = true, data = new { standardName = result.StandardName, details = result.Details } });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"查询员工薪酬明細失败: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPendingReview()
        {
            try
            {
                var data = await _sgService.GetPendingReviewHumanFilesAsync();
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHumanFilesForGrant(string grantId, int? checkStatus)
        {
            try
            {
                if (string.IsNullOrEmpty(grantId))
                {
                    return Json(new { success = false, message = "薪酬单ID不能为空" });
                }
                var data = await _sgService.GetHumanFilesByGrantIdAsync(grantId, checkStatus);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Search(string grantId, string keyword, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var data = await _sgService.SearchGrantsAsync(grantId, keyword, startDate, endDate);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGrantDetails([FromBody] UpdateDetailsRequest request)
        {
            try
            {
                var result = await _sgService.UpdateHumanFileSalaryDetailsAsync(request.GrantId, request.Details);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRegistration([FromBody] SubmitRegistrationRequest request)
        {
            try
            {
                var result = await _sgService.SubmitRegistrationAsync(request.GrantId, request.RegisterName);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitReview([FromBody] SubmitReviewRequest request)
        {
            try
            {
                var result = await _sgService.SubmitReviewAsync(request.GrantId, request.IsApproved, request.Checker);
                return Json(new { success = result.success, message = result.message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }


    public class UpdateDetailsRequest
    {
        public string GrantId { get; set; }
        public List<HumanFileUpdateDetail> Details { get; set; }
    }

    public class SubmitRegistrationRequest
    {
        public string GrantId { get; set; }
        public string RegisterName { get; set; }
    }

    public class SubmitReviewRequest
    {
        public string GrantId { get; set; }
        public bool IsApproved { get; set; }
        public string Checker { get; set; }
    }
}
