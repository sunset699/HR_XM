using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    public class EIController : Controller
    {
        private readonly IEIService _eiService;

        public EIController(IEIService eiService)
        {
            _eiService = eiService;
        }

        // 返回面试登记视图
        public IActionResult Register()
        {
            return View();
        }

        // 返回面试筛选视图
        public IActionResult Screening()
        {
            return View();
        }


        // --- API Endpoints (保持不变) ---

        // 获取待面试简历列表
        [HttpGet]
        public async Task<IActionResult> GetPendingResumes()
        {
            var data = await _eiService.GetPendingInterviewResumesAsync();
            return Ok(new { success = true, data });
        }

        // 获取待筛选面试列表
        [HttpGet]
        public async Task<IActionResult> GetPendingScreenings()
        {
            var data = await _eiService.GetPendingScreeningInterviewsAsync();
            return Ok(new { success = true, data });
        }

        // 获取单个简历详情
        [HttpGet]
        public async Task<IActionResult> GetResumeDetails(int id)
        {
            var data = await _eiService.GetResumeByIdAsync(id);
            if (data == null) return NotFound(new { success = false, message = "未找到简历" });
            return Ok(new { success = true, data });
        }

        // 获取单个面试详情
        [HttpGet]
        public async Task<IActionResult> GetInterviewDetails(int id)
        {
            var data = await _eiService.GetInterviewDetailsByIdAsync(id);
            if (data == null) return NotFound(new { success = false, message = "未找到面试记录" });
            return Ok(new { success = true, data });
        }

        // 移除 GetUsers 方法，因为它现在由 UserController 提供

        // 提交面试登记
        [HttpPost]
        public async Task<IActionResult> SubmitInterview([FromBody] EI interview)
        {
            if (interview == null)
            {
                return BadRequest(new { success = false, message = "无效的数据" });
            }
            interview.RegistTime = DateTime.Now;
            var result = await _eiService.AddInterviewAsync(interview);
            if (result)
            {
                return Ok(new { success = true, message = "登记成功" });
            }
            return StatusCode(500, new { success = false, message = "登记失败，请稍后重试" });
        }

        // 提交面试筛选结果
        [HttpPost]
        public async Task<IActionResult> SubmitScreening([FromBody] ScreeningRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "无效的数据" });
            }
            var result = await _eiService.UpdateScreeningResultAsync(request.InterviewId, request.Checker, request.Result, request.Comment);
            if (result)
            {
                return Ok(new { success = true, message = "筛选成功" });
            }
            return StatusCode(500, new { success = false, message = "筛选失败，请稍后重试" });
        }

        // 用于接收筛选请求的辅助类
        public class ScreeningRequest
        {
            public int InterviewId { get; set; }
            public string Checker { get; set; }
            public string Result { get; set; }
            public string Comment { get; set; }
        }
    }
}


