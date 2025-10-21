using Dapper;
using DAO;
using IServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Services; // 引用Services命名空间

namespace HR.Controllers
{
    public class HFController : Controller
    {
        private readonly IHFService _hfService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IERServices _erService;

        public HFController(IHFService hfService, IWebHostEnvironment webHostEnvironment, IERServices erService)
        {
            _hfService = hfService;
            _webHostEnvironment = webHostEnvironment;
            _erService = erService;
        }

        public IActionResult Register() => View();
        public IActionResult Review() => View();
        public IActionResult Select() => View();
        public IActionResult Update() => View();
        public IActionResult Delete() => View();
        public IActionResult Recovery() => View();
        public IActionResult Destroy() => View();

        [HttpGet]
        public async Task<IActionResult> GetERList()
        {
            try
            {
                var erServices = new ERServices();
                var resumeList = await erServices.GetERAsyncTHREE();
                return Json(resumeList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "获取简历列表失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetERById(int id)
        {
            try
            {
                var erServices = new ERServices();
                var resume = await erServices.GetERByResIdAsync(id);
                if (resume == null)
                {
                    return Json(new { success = false, message = "未找到指定的简历记录" });
                }
                return Json(new { success = true, data = resume });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "获取简历详情失败: " + ex.Message });
            }
        }


        // --- API Endpoints ---

        [HttpPost]
        public async Task<IActionResult> SearchEmployees([FromBody] JsonElement searchModel)
        {
            try
            {
                var employees = await _hfService.SearchHFAsync(searchModel);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "查询档案失败: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetUncheckedEmployeeList([FromBody] JsonElement searchModel)
        {
            try
            {
                var employees = await _hfService.GetUncheckedHFAsync(searchModel);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "查询待处理档案失败: " + ex.Message });
            }
        }

        // --- 新增 API Endpoints ---

        [HttpPost]
        public async Task<IActionResult> SearchDeletedEmployees([FromBody] JsonElement searchModel)
        {
            try
            {
                var employees = await _hfService.SearchDeletedHFAsync(searchModel);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "查询已删除档案失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeletedEmployees()
        {
            try
            {
                var employees = await _hfService.GetAllDeletedHFAsync();
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "获取已删除档案列表失败: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SoftDeleteEmployee(int id)
        {
            try
            {
                var result = await _hfService.SoftDeleteHFAsync(id);
                if (result > 0)
                    return Json(new { success = true, message = "档案删除成功！" });
                return Json(new { success = false, message = "档案删除失败。" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "操作失败: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RecoverEmployee(int id)
        {
            try
            {
                var result = await _hfService.RecoverHFAsync(id);
                if (result > 0)
                    return Json(new { success = true, message = "档案恢复成功！" });
                return Json(new { success = false, message = "档案恢复失败。" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "操作失败: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DestroyEmployee(int id)
        {
            try
            {
                var result = await _hfService.DestroyHFAsync(id);
                if (result > 0)
                    return Json(new { success = true, message = "档案已永久删除！" });
                return Json(new { success = false, message = "永久删除失败。" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "操作失败: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee([FromBody] HF hf)
        {
            try
            {
                hf.ChangeTime = DateTime.Now;
                hf.LastlyChangeTime = DateTime.Now;
                var result = await _hfService.UpdateHFAsync(hf);

                if (result > 0)
                {
                    return Json(new { success = true, message = "变更成功！" });
                }
                else
                {
                    return Json(new { success = false, message = "变更失败，请稍后再试。" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "服务器内部错误: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "未选择任何文件" });
            }

            try
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "portraits");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                string imageUrl = "/images/portraits/" + uniqueFileName;
                return Json(new { success = true, message = "上传成功", url = imageUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "上传失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var employee = await _hfService.GetHFByIdAsync(id);
                if (employee == null)
                {
                    return Json(new { success = false, message = "未找到指定的档案记录" });
                }
                return Json(new { success = true, data = employee });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "获取档案详情失败: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitReview([FromBody] HF hf)
        {
            try
            {
                hf.CheckTime = DateTime.Now;
                var result = await _hfService.UpdateReviewAsync(hf);

                if (result > 0)
                {
                    return Json(new { success = true, message = "复核成功！" });
                }
                else
                {
                    return Json(new { success = false, message = "复核失败，请稍后再试。" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "服务器内部错误: " + ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeList()
        {
            try
            {
                var employees = await _hfService.GetAllHF();
                return Json(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "获取档案列表失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetNextHumanId()
        {
            try
            {
                var nextId = await _hfService.GetNextHumanIdAsync();
                return Json(new { success = true, humanId = nextId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "获取最新档案编号失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetFirstKindOptions()
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT FirstKindId AS value, FirstKindName AS label, CAST(0 AS BIT) AS leaf FROM CFFK";
                    var data = await connection.QueryAsync(sql);
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "获取I级机构失败: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSecondKindOptions(string firstKindId)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT SecondKindId AS value, SecondKindName AS label, CAST(0 AS BIT) AS leaf FROM CFSK WHERE FirstKindId = @FirstKindId";
                    var data = await connection.QueryAsync(sql, new { FirstKindId = firstKindId });
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "获取II级机构失败: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetThirdKindOptions(string secondKindId)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT ThirdKindId AS value, ThirdKindName AS label, CAST(1 AS BIT) AS leaf FROM CFTK WHERE SecondKindId = @SecondKindId";
                    var data = await connection.QueryAsync(sql, new { SecondKindId = secondKindId });
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "获取III级机构失败: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMajorKindOptions()
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT MajorKindId AS value, MajorKindName AS label FROM CMK";
                    var data = await connection.QueryAsync(sql);
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "获取职位分类失败: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMajorOptions(string majorKindId)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT MajorId AS value, MajorName AS label FROM CM WHERE MajorKindId = @MajorKindId";
                    var data = await connection.QueryAsync(sql, new { MajorKindId = majorKindId });
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "获取职位名称失败: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryStandards()
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT StandardId, StandardName, SalarySum FROM SS WHERE CheckStatus = 1";
                    var data = await connection.QueryAsync(sql);
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "获取薪酬标准失败: " + ex.Message);
            }
        }

        [HttpPost]
        // 核心修正：移除 [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromBody] HF hf, [FromQuery] int resId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // 返回包含详细验证错误的 BadRequest
                    return BadRequest(ModelState);
                }

                hf.RegistTime = DateTime.Now;
                var result = await _hfService.AddHF(hf);

                if (result > 0)
                {
                    var erServices = new ERServices();
                    await erServices.UpdatePassCheckCommentAsync(resId, "已登记", 4);

                    return Json(new { success = true, message = "登记成功！" });
                }
                else
                {
                    return Json(new { success = false, message = "登记失败，请稍后再试。" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "服务器内部错误: " + ex.Message });
            }
        }
    }
}

