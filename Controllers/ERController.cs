using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Threading.Tasks;

namespace HR.Controllers
{
    public class ERController : Controller
    {
        private readonly IERServices _erServices;

        public ERController(IERServices erServices)
        {
            _erServices = erServices;
        }

        public IActionResult Index() => View();
        public IActionResult Index2() => View();
        public IActionResult Index3() => View();

        [HttpGet("/api/ER/GetAllER")]
        public async Task<IActionResult> GetAllER()
        {
            var erList = await _erServices.GetERAsync();
            return Ok(erList);
        }

        [HttpGet("/api/ER/GetERAsyncTWO")]
        public async Task<IActionResult> GetERAsyncTWO()
        {
            var erList = await _erServices.GetERAsyncTWO();
            return Ok(erList);
        }

        [HttpGet("/api/ER/GetERAsyncTHREE")]
        public async Task<IActionResult> GetERAsyncTHREE()
        {
            var erList = await _erServices.GetERAsyncTHREE();
            return Ok(erList);
        }

        [HttpGet("/api/ER/GetCombinedDataByResId")]
        public async Task<IActionResult> GetCombinedDataByResId(int resId)
        {
            var combinedData = await _erServices.GetCombinedDataByResIdAsync(resId);
            if (combinedData == null)
            {
                return NotFound(new { success = false, message = "未找到指定的简历记录" });
            }
            return Ok(combinedData);
        }
        [HttpGet("/api/ER/GetEIByHumanName")]
        public async Task<IActionResult> GetEIByHumanName(string humanName)
        {
            try
            {
                var eiData = await _erServices.GetEIByHumanNameAsync(humanName);
                if (eiData == null)
                {
                    return Ok(new { }); 
                }
                return Ok(eiData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("/api/ER/UpdatePassCheckComment")]
        public async Task<IActionResult> UpdatePassCheckComment([FromBody] UpdateRequest request)
        {
            try
            {
                bool result = await _erServices.UpdatePassCheckCommentAsync(request.ResId, request.PassCheckComment, request.CheckStatus);
                if (result)
                {
                    bool emailSent = request.PassCheckComment == "通过";
                    return Ok(new { success = true, message = "更新成功", emailSent });
                }
                return BadRequest(new { success = false, message = "更新失败" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"服务器内部错误: {ex.Message}" });
            }
        }

        [HttpPost("/api/ER/UpdatePassPassComment")]
        public async Task<IActionResult> UpdatePassPassComment([FromBody] UpdateRequest request)
        {
            try
            {
                bool result = await _erServices.UpdatePassPassCommentAsync(request.ResId, request.PassPassComment, request.CheckStatus);

                if (result)
                {
                    bool emailSent = request.PassPassComment == "通过";
                    return Ok(new { success = true, message = "更新成功", emailSent });
                }
                return BadRequest(new { success = false, message = "更新失败" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"服务器内部错误: {ex.Message}" });
            }
        }

        public class UpdateRequest
        {
            public int ResId { get; set; }
            public string PassCheckComment { get; set; }
            public string PassPassComment { get; set; }
            public int CheckStatus { get; set; }
        }
    }
}

